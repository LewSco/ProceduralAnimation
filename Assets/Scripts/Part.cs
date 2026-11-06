using UnityEngine;

public class Part
{
    public Vector3 Position { get; set; }
    public Vector3 PrevPosition { get; set; }
    public float InverseMass { get; set; }
    public float CollisionRadius { get; set; }
    public string Name { get; set; }

    public bool Pinned { get; set; }

    public Vector3 Velocity { get; set; }


    public Part(Vector3 pos, float mass, float colRad, string name) 
    {
        Position = pos;
        InverseMass = mass != 0 ? 1 / mass : 1;
        CollisionRadius = colRad;
        Name = name;
        Pinned = false;
        Velocity = Vector3.zero;
    }


    public void Predict(float dt)
    {
        Velocity += Physics.gravity * dt;

        PrevPosition = Position;
        Position += Velocity * Time.fixedDeltaTime;
    }

    public void UpdateVelocity(float dt) 
    {
        Velocity = (Position - PrevPosition) / dt;
    }
}