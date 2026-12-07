using Constraint;
using System.Collections.Generic;
using UnityEngine;

public class ProceduralBody : MonoBehaviour
{
    [SerializeField] private List<BluePart> _blueprint;
    [SerializeField] private float _steps;

    private List<Part> _parts;
    private List<AbstractConstraint> _constraints;

    private void Awake()
    {
        _parts = new List<Part>();
        _constraints = new List<AbstractConstraint>();

        foreach (var bluePart in _blueprint)
        {
            _parts.Add(new Part(bluePart));
        }
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime / _steps;

        for (int i = 0; i < _steps; i++)
        {
            // store positions
            // predict velocity and gravity
            foreach (Part part in _parts)
                part.Predict(dt);

            foreach (var constraint in _constraints)
                constraint.Apply(dt);

            foreach (Part part in _parts)
                part.UpdateVelocity(dt);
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