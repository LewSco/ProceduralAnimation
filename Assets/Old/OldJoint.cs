using UnityEngine;

public class OldJoint : MonoBehaviour
{

    [SerializeField] private Vector3 _axis;
    [SerializeField] private float _minAngle;
    [SerializeField] private float _maxAngle;
    private Vector3 _startOffset;

    public Vector3 Axis { get { return _axis; } }
    public Vector3 StartOffset { get { return _startOffset; } }
    public float MinAngle { get { return _minAngle; } }
    public float MaxAngle { get { return _maxAngle; } }

    void Awake()
    {
        _startOffset = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
