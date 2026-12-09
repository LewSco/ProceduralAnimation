using Constraint;
using System.Collections.Generic;
using UnityEngine;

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
    private BodyData _bodyData;

    private void Awake()
    {
        _parts = new List<Part>();
        _bodyConsts = new List<AbstractConstraint>();
        _chunkConsts = new List<AbstractConstraint>();

        BlueChunk body = _blueprint.Find(c => c.Type == BlueChunk.ChunkType.Body);

        if (body == null)
            throw new System.InvalidOperationException("Procedural Body Generation Error: Creature body not found!");

        _parts.AddRange(body.GenerateParts());
        _bodyConsts.AddRange(body.GenerateConstraints(_layerMask, _sharedSphere, null));

        _bodyData = new BodyData(_parts[0], _parts[1], _parts[2]);

        foreach (var chunk in _blueprint)
        {
            if (chunk != body)
            {
                _parts.AddRange(chunk.GenerateParts());
                _chunkConsts.AddRange(chunk.GenerateConstraints(_layerMask, _sharedSphere, _bodyData));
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

            _bodyData.Update();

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

    public void Update()
    {
        _center = (_front.Position + _backLeft.Position + _backRight.Position) / 3;

        Vector3 forward = _front.Position - (_backLeft.Position + (_backRight.Position - _backLeft.Position) / 2);
        Vector3 up = Vector3.Cross(forward, _backRight.Position - _backLeft.Position);
        _rotation = Quaternion.LookRotation(forward, up);
    }
}