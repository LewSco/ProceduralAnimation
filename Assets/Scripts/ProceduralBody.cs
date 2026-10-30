using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// To do:
///  - Get parts working
///  - Make more complex set up for making parts more vs less rigid
///  - add system for limb placement
///  - Add a model to manipulate
/// </summary>


public class ProceduralBody : MonoBehaviour
{
    [SerializeField] private List<BluePart> _blueprint;

    [SerializeField] private float _steps;

    private List<Part> _parts;

    private void Awake()
    {
        _parts = new List<Part>();

        foreach (var bluePart in _blueprint)
        {
            _parts.Add(new Part(bluePart.transform.position, bluePart.Mass, bluePart.CollisionRadius, bluePart.name));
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
            {
                part.Predict(dt);
            }
        }
    }
}
