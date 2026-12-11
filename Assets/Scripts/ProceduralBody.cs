using Constraint;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// still to do:
///  - Stepping arc animation.
///  - Control for staggered stepping to avoid every foot moving together.
///  - Have feet check for ground to work on uneven terrain and look for best spot to stand.
///  - Add actual 3D model of a creature and figure out how to link it up.
///  - adjust leg constraint compliance and part mass to give desired look
///  - add more complex body morement controls that add a more weighty look to the body as it moves.
/// </summary>

public class ProceduralBody : MonoBehaviour
{
    [SerializeField] private List<BlueChunk> _blueprint;
    [SerializeField][Min(1)] private int _steps;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private SphereCollider _sharedSphere;
    [SerializeField][Range(0, 1)] private float _damping = 0.1f;

    private List<Part> _parts;
    private List<AbstractConstraint> _bodyConsts;
    private List<AbstractConstraint> _chunkConsts;
    public BodyData Data 
    {
        get;
        private set;
    }
    public List<TargetConstraint> BodyTargets
    {
        get;
        private set;
    }

    public List<TargetConstraint> FootTargets
    {  
        get; 
        private set; 
    }
    

    private void Awake()
    {
        _parts = new List<Part>();
        _bodyConsts = new List<AbstractConstraint>();
        _chunkConsts = new List<AbstractConstraint>();

        BodyTargets = new List<TargetConstraint>();
        FootTargets = new List<TargetConstraint>(); 

        BlueChunk body = _blueprint.Find(c => c.Type == BlueChunk.ChunkType.Body);

        if (body == null)
            throw new System.InvalidOperationException("Procedural Body Generation Error: Creature body not found!");

        _parts.AddRange(body.GenerateParts());
        _bodyConsts.AddRange(body.GenerateConstraints(_layerMask, _sharedSphere, null));
        BodyTargets.AddRange(body.Targets);

        Data = new BodyData(_parts[0], _parts[1], _parts[2]);

        foreach (var chunk in _blueprint)
        {
            if (chunk != body)
            {
                _parts.AddRange(chunk.GenerateParts());
                _chunkConsts.AddRange(chunk.GenerateConstraints(_layerMask, _sharedSphere, Data));

                if (chunk.Type == BlueChunk.ChunkType.Leg)
                    FootTargets.Add(chunk.Targets[0]);
            }
            
            Destroy(chunk.gameObject);
        }
    }

    private void FixedUpdate()
    {
        float stepDelta = Time.fixedDeltaTime / _steps;

        for (int i = 0; i < _steps; i++)
        {
            // store positions
            // predict velocity and gravity
            foreach (Part part in _parts)
                part.Predict(stepDelta);

            foreach (var constraint in _bodyConsts)
                constraint.Apply(stepDelta);

            Data.Update();

            foreach (var constraint in _chunkConsts)
                constraint.Apply(stepDelta);

            foreach (Part part in _parts)
                part.UpdateVelocity(stepDelta, _damping);
        }

        
    }

    private void OnDrawGizmos()
    {
        if (_parts == null)
            return;

        foreach (Part part in _parts)
            part.DebugDraw();

        foreach (AbstractConstraint constraints in _bodyConsts)
            constraints.DebugDraw();

        foreach (AbstractConstraint constraints in _chunkConsts)
            constraints.DebugDraw();
    }
}

public class BodyData 
{
    private Part _front, _backLeft, _backRight;
    private Quaternion _rotation;
    private Vector3 _center;

    public Vector3 Center { get { return _center;  } }
    public Quaternion Rotation { get { return _rotation; } }

    public BodyData(Part front, Part backLeft, Part backRight)
    {
        _front = front;
        _backLeft = backLeft;
        _backRight = backRight;

        Update();
    }

    public BodyData(Vector3 frontPos, Vector3 backLeftPos, Vector3 backRightPos)
    {
        CalculateData(frontPos, backLeftPos, backRightPos);
    }

    public void Update()
    {
        CalculateData(_front.Position, _backLeft.Position, _backRight.Position);
    }

    public void CalculateData(Vector3 frontPos, Vector3 backLeftPos, Vector3 backRightPos) 
    {
        _center = (frontPos + backLeftPos + backRightPos) / 3;

        Vector3 forward = frontPos - (backLeftPos + (backRightPos - backLeftPos) / 2);
        Vector3 up = Vector3.Cross(forward, backRightPos - backLeftPos);
        _rotation = Quaternion.LookRotation(forward, up);
    }
}