using UnityEngine;

public class BluePart : MonoBehaviour
{
    [SerializeField] private float _mass;
    [SerializeField] private float _collisionRadius;

    public float Mass { get { return _mass; } }
    public float CollisionRadius { get { return _collisionRadius; } }
}
