using UnityEngine;
using Constraint;
using System.Collections.Generic;
using Collision = Constraint.Collision;

public class BlueChunk : MonoBehaviour
{
    [SerializeField] private ChunkType _chunkType;
    [SerializeReference] private ChunkParams _chunkParams;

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
    public abstract List<AbstractContraint> GenerateConstraints();
    public abstract List<AbstractContraint> GenerateCollisions(int terrainLayer, SphereCollider sharedSphere);
}

[System.Serializable]
public class BodyParams : ChunkParams 
{
    [SerializeField] private BluePart _frontBlue;
    [SerializeField] private BluePart _backLeftBlue;
    [SerializeField] private BluePart _backRightBlue;

    private Part _frontPart, _backLeftPart, _backRightPart;
    
    public override List<Part> GenerateParts() 
    {
        _frontPart = new(_frontBlue);
        _backLeftPart = new(_backLeftBlue);
        _backRightPart = new(_backRightBlue);

        return new List<Part>() { _frontPart, _backLeftPart, _backRightPart };
    }

    public override List<AbstractContraint> GenerateConstraints()
    {
        return new List<AbstractContraint>()
        {
            new Distance(_compliance, _frontPart, _backLeftPart),
            new Distance(_compliance, _backLeftPart, _backRightPart),
            new Distance(_compliance, _backRightPart, _frontPart)
        };
    }

    public override List<AbstractContraint> GenerateCollisions(int terrainLayer, SphereCollider sharedSphere)
    {
        return new List<AbstractContraint>() 
        {
            new Collision(_frontPart, terrainLayer, sharedSphere),
            new Collision(_backLeftPart, terrainLayer, sharedSphere),
            new Collision(_backRightPart, terrainLayer, sharedSphere)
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
    [SerializeField][Range(0, 1)] private float _straightFraction = 0.05f;
    [SerializeField][Range(0, 180)] private float _driftAngle = 90;

    private List<Part> _parts;
    private List<int> _guideIndices; 

    public LegParams() { _compliance = 0f; }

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

    public override List<AbstractContraint> GenerateConstraints()
    {
        List<AbstractContraint> cons = new List<AbstractContraint>();

        for(int i = 1; i < _parts.Count; i++)
        {
            cons.Add(new Distance(_compliance, _parts[i - 1], _parts[i]));
        }

        return cons;
    }

    public override List<AbstractContraint> GenerateCollisions(int terrainLayer, SphereCollider sharedSphere) 
    {
        List<AbstractContraint> cons = new List<AbstractContraint>();

        for (int i = 0; i < _parts.Count; i++)
        {
            cons.Add(new Collision(_parts[i], terrainLayer, sharedSphere));
        }

        return cons;
    }

    public List<AbstractContraint> GenerateJointConstraints(Orientation bodyOri) 
    {
        List<AbstractContraint> cons = new List<AbstractContraint>();
        foreach (int index in _guideIndices) 
        {
            cons.Add(new Pole(_parts[index], _parts[index - 1], _parts[index + 1],
                    bodyOri, _looseness, _straightFraction, _driftAngle));
        }

        for (int i = 1; i < _parts.Count - 1; i++)
        {
            cons.Add(new Distance(_bendiness, _parts[i - 1], _parts[i + 1]));
        }

        return cons;
    }
}