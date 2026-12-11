using UnityEngine;
using Constraint;
using System.Collections.Generic;
using CollisionConstraint = Constraint.CollisionConstraint;

public class BlueChunk : MonoBehaviour
{
    [SerializeField] private ChunkType _chunkType;
    [SerializeReference] private ChunkParams _chunkParams;

    public ChunkType Type { get { return _chunkType; } }

    public List<TargetConstraint> Targets 
    {
        get 
        {
            List<TargetConstraint> targets = new List<TargetConstraint>();

            if (_chunkType == ChunkType.Body)
                targets.AddRange((_chunkParams as BodyParams).BodyTargets);
            if (_chunkType == ChunkType.Leg)
                targets.Add((_chunkParams as LegParams).FootTarget);

            return targets;
        }
    }

    public List<Part> GenerateParts() 
    {
        if (_chunkParams == null)
            throw new System.InvalidOperationException("Chunk Parts Generation Failure: chunkParams are null!");

        return _chunkParams.GenerateParts();
    }

    public List<AbstractConstraint> GenerateConstraints(int layerMask, SphereCollider sharedSphere, 
        BodyData bodyData = null) 
    {
        List<AbstractConstraint> cons = new List<AbstractConstraint>();

        if (_chunkParams == null)
            throw new System.InvalidOperationException("Chunk Constraints Generation Failure: chunkParams are null!");

        cons = _chunkParams.GenerateConstraints(bodyData);
        cons.AddRange(_chunkParams.GenerateCollisions(layerMask, sharedSphere));

        return cons;
    }

    private void OnValidate()
    {
        switch (_chunkType) 
        {
            case ChunkType.Body:
                if (_chunkParams is not BodyParams)
                    _chunkParams = new BodyParams();
                break;

            case ChunkType.Leg:
                if (_chunkParams is not LegParams)
                    _chunkParams = new LegParams();
                break;

            default:
                _chunkParams = null;
                break;
        }
    }

    public enum ChunkType
    {
        None,
        Body,
        Leg
    }
}

[System.Serializable]
public abstract class ChunkParams
{
    [SerializeField][Min(0)] protected float _compliance = 0.0001f;

    public abstract List<Part> GenerateParts();
    public abstract List<AbstractConstraint> GenerateConstraints(BodyData bodyOri = null);
    public abstract List<AbstractConstraint> GenerateCollisions(int layerMask, SphereCollider sharedSphere);
}

[System.Serializable]
public class BodyParams : ChunkParams 
{
    [SerializeField] private BluePart _frontBlue;
    [SerializeField] private BluePart _backLeftBlue;
    [SerializeField] private BluePart _backRightBlue;

    [SerializeField] private float _targetCompliance;

    private Part _frontPart, _backLeftPart, _backRightPart;

    public List<TargetConstraint> BodyTargets 
    {
        get;
        private set;
    }
    
    public override List<Part> GenerateParts() 
    {
        if (_frontBlue == null || _backLeftBlue == null || _backRightBlue == null)
            throw new System.InvalidOperationException("Body Parts Generation Failure: one or more blue parts are null!");

        _frontPart = new(_frontBlue);
        _backLeftPart = new(_backLeftBlue);
        _backRightPart = new(_backRightBlue);

        return new List<Part>() { _frontPart, _backLeftPart, _backRightPart };
    }

    public override List<AbstractConstraint> GenerateConstraints(BodyData bodyData = null)
    {
        if (_frontPart == null || _backLeftPart == null || _backRightPart == null)
            throw new System.InvalidOperationException("Body Constraints Generation Failure: one or more body parts are null!");

        List<AbstractConstraint> constraints = new List<AbstractConstraint>();

        BodyTargets = new List<TargetConstraint>() 
        {
            new (_targetCompliance, _frontPart, _frontPart.Position),
            new (_targetCompliance, _backLeftPart, _backLeftPart.Position),
            new (_targetCompliance, _backRightPart, _backRightPart.Position)
        };

        constraints.AddRange(BodyTargets);
        constraints.Add(new DistanceConstraint(_compliance, _frontPart, _backLeftPart));
        constraints.Add(new DistanceConstraint(_compliance, _backLeftPart, _backRightPart));
        constraints.Add(new DistanceConstraint(_compliance, _backRightPart, _frontPart));

        return constraints;
    }

    public override List<AbstractConstraint> GenerateCollisions(int layerMask, SphereCollider sharedSphere)
    {
        if (_frontPart == null || _backLeftPart == null || _backRightPart == null)
            throw new System.InvalidOperationException("Body Collision Generation Failure: one or more body parts are null!");

        return new List<AbstractConstraint>() 
        {
            new CollisionConstraint(_frontPart, layerMask, sharedSphere),
            new CollisionConstraint(_backLeftPart, layerMask, sharedSphere),
            new CollisionConstraint(_backRightPart, layerMask, sharedSphere)
        };
    }
}

[System.Serializable]
public class LegParams : ChunkParams
{
    [SerializeField] private BluePart _root;
    [SerializeField] private List<BluePart> _guideJoints;
    [SerializeField][Min(0)] private float _bendiness = 0.002f; // bend compliance
    [SerializeField][Min(0)] private float _looseness = 0.01f; // pole compliance
    [SerializeField][Min(0)] private float _footSlide = 0.001f; // foot compliance
    [SerializeField][Range(0, 1)] private float _straightFraction = 0.05f;
    [SerializeField][Range(0, 180)] private float _driftAngle = 90;

    private List<Part> _parts;
    private List<int> _guideIndices;

    public TargetConstraint FootTarget 
    {
        get; 
        private set; 
    }

    public LegParams() 
    {
        _compliance = 0f; // leg default
    }

    public override List<Part> GenerateParts()
    {
        BluePart curr = _root;
        _parts = new List<Part>() { new(curr) };
        _guideIndices = new();

        while (curr.transform.childCount > 0)
        {
            curr = curr.transform.GetChild(0).GetComponent<BluePart>();
            _parts.Add(new(curr));

            if (_guideJoints.Contains(curr))
                _guideIndices.Add(_parts.Count - 1);
        }
        
        return _parts;
    }

    public override List<AbstractConstraint> GenerateConstraints(BodyData bodyData)
    {
        List<AbstractConstraint> cons = new List<AbstractConstraint>();

        if (_parts == null)
            throw new System.InvalidOperationException("Leg Constraints Generation Failure: parts must be generated first!");

        if (bodyData == null)
        {
            Debug.LogError("Leg Constraint Generation Error: body orientation is null!");
        }
        else
        {
            cons.Add(new BodyPinConstraint(_parts[0], bodyData));

            foreach (int index in _guideIndices)
            {
                if (!(index < 1 || index >= _parts.Count - 1))
                    cons.Add(new PoleConstraint(_parts[index], _parts[index - 1], _parts[index + 1],
                        bodyData, _looseness, _straightFraction, _driftAngle));
            }
        }

        TargetConstraint footTrg = new TargetConstraint(_footSlide, _parts[^1], _parts[^1].Position);

        cons.Add(footTrg);
        FootTarget = footTrg;

        if (_compliance > _bendiness)
        {
            cons.AddRange(GenerateDistance());
            cons.AddRange(GenerateBends());
        }
        else
        {
            cons.AddRange(GenerateBends());
            cons.AddRange(GenerateDistance());
        }

        return cons;
    }

    public override List<AbstractConstraint> GenerateCollisions(int layerMask, SphereCollider sharedSphere) 
    {
        List<AbstractConstraint> cons = new List<AbstractConstraint>();

        if (_parts == null)
            throw new System.InvalidOperationException("Leg Collisions Generation Failure: parts must be generated first!");

        for (int i = 1; i < _parts.Count; i++)
        {
            cons.Add(new CollisionConstraint(_parts[i], layerMask, sharedSphere));
        }

        return cons;
    }

    private List<AbstractConstraint> GenerateDistance() 
    {
        List<AbstractConstraint> cons = new List<AbstractConstraint>();

        for (int i = 1; i < _parts.Count; i++)
        {
            cons.Add(new DistanceConstraint(_compliance, _parts[i - 1], _parts[i]));
        }

        return cons;
    }

    private List<AbstractConstraint> GenerateBends() 
    {
        List<AbstractConstraint> cons = new List<AbstractConstraint>();

        for (int i = 1; i < _parts.Count - 1; i++)
        {
            cons.Add(new DistanceConstraint(_bendiness, _parts[i - 1], _parts[i + 1]));
        }

        return cons;
    }
}