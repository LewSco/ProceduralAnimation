using UnityEngine;

public class Joint : MonoBehaviour
{

    [SerializeField] private Vector3 _axis;
    private Vector3 _startOffset;

    public Vector3 Axis { get { return _axis; } }
    public Vector3 StartOffset { get { return _startOffset; } }

    void Awake()
    {
        _startOffset = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
