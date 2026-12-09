using UnityEngine;

public class Part
{
    public Vector3 Position { get; set; }
    public Vector3 PrevPosition { get; set; }
    public float CollisionRadius { get; set; }
    public string Name { get; set; }

    public bool Pinned { get; set; }

    public Vector3 Velocity { get; set; }

    private float _inverseMass;
    public float InverseMass 
    {
        get 
        {
            return Pinned ? 0 : _inverseMass; 
        }
        set 
        { 
            _inverseMass = value; 
        }
    }


    public Part(Vector3 pos, float mass, float colRad, string name, bool pinned) 
    {
        Build(pos, mass, colRad, name, pinned);
    }

    public Part(BluePart part) 
    {
        Build(part.transform.position, part.Mass, part.CollisionRadius, part.name, part.Pinned);
    }

    private void Build(Vector3 pos, float mass, float colRad, string name, bool pinned) 
    {
        Position = pos;
        InverseMass = mass != 0 ? 1 / mass : 1;
        CollisionRadius = colRad;
        Name = name;
        Pinned = pinned;
        Velocity = Vector3.zero;
    }

    public void Predict(float stepDelta)
    {
        if (!Pinned)
            Velocity += Physics.gravity * stepDelta;

        PrevPosition = Position;
        Position += Velocity * stepDelta;
    }

    public void UpdateVelocity(float stepDelta, float damping) 
    {
        Velocity = (Position - PrevPosition) / stepDelta;
        Velocity *= 1 - damping * stepDelta;
    }

    public void DebugDraw() 
    {
        Gizmos.DrawSphere(Position, 0.1f);
    }
}