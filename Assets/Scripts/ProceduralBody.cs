using Constraint;
using System.Collections.Generic;
using UnityEngine;

public class ProceduralBody : MonoBehaviour
{
    [SerializeField] private List<BlueChunk> _blueprint;
    [SerializeField][Min(1)] private int _steps;
    [SerializeField] private int _terrainLayer;
    [SerializeField] private SphereCollider _sharedSphere;

    private List<Part> _parts;
    
    private List<AbstractConstraint> _bodyConsts;
    private List<AbstractConstraint> _chunkConsts;
    private Orientation _bodyOri;

    private void Awake()
    {
        _parts = new List<Part>();
        _bodyConsts = new List<AbstractConstraint>();
        _chunkConsts = new List<AbstractConstraint>();

        BlueChunk body = _blueprint.Find(c => c.Type == BlueChunk.ChunkType.Body);

        if (body == null)
            throw new System.InvalidOperationException("Procedural Body Generation Error: Creature body not found!");

        _parts.AddRange(body.GenerateParts());
        _bodyConsts.AddRange(body.GenerateConstraints(_terrainLayer, _sharedSphere, null));

        _bodyOri = new Orientation(_parts[0], _parts[1], _parts[2]);

        foreach (var chunk in _blueprint)
        {
            if (chunk == body)
                continue;

            _parts.AddRange(chunk.GenerateParts());
            _chunkConsts.AddRange(chunk.GenerateConstraints(_terrainLayer, _sharedSphere, _bodyOri));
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

            _bodyOri.Update();

            foreach (var constraint in _chunkConsts)
                constraint.Apply(stepDelta);

            foreach (Part part in _parts)
                part.UpdateVelocity(stepDelta);
        }
    }
}

public class Orientation 
{
    private Part _front, _backLeft, _backRight;
    private Quaternion _rotation;

    public Quaternion Rotation { get { return _rotation; } }

    public Orientation(Part front, Part backLeft, Part backRight)
    {
        _front = front;
        _backLeft = backLeft;
        _backRight = backRight;

        Update();
    }

    public void Update()
    {
        Vector3 forward = _front.Position - (_backLeft.Position + (_backRight.Position - _backLeft.Position) / 2);
        Vector3 up = Vector3.Cross(forward, _backRight.Position - _backLeft.Position);
        _rotation = Quaternion.LookRotation(forward, up);
    }
}