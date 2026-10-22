using System.Collections.Generic;
using UnityEngine;

public class MasterJoint : MonoBehaviour
{
    [SerializeField] private List<Joint> _joints;
    [SerializeField] private GameObject _trg;
    [SerializeField] private Link _linkPrefab;
    [SerializeField] private float _learningRate;
    [SerializeField] private float _samplingDistance;

    private float[] _angles;

    private void Awake()
    {
        _angles = new float[_joints.Count];

        for (int i = 1; i < _joints.Count; i++) 
        {
            Link link = Instantiate(_linkPrefab);
            link.Initialise(_joints[i - 1].gameObject, _joints[i].gameObject);
        }
    }

    private void Update()
    {
        InverseKinematics(_trg.transform.position, _angles);

        for (int i = 0; i < _joints.Count; i++)
        {
            _joints[i].transform.localRotation = 
                Quaternion.AngleAxis(_angles[i], _joints[i].Axis); 
        }
    }

    public Vector3 ForwardKinematics(float[] angs) 
    {
        Vector3 prvPnt = _joints[0].transform.position;
        Quaternion rot = Quaternion.identity;

        for (int i = 1; i < _joints.Count; i++) 
        {
            rot *= Quaternion.AngleAxis(angs[i - 1], _joints[i - 1].Axis);

            Vector3 nxtPnt = prvPnt + rot * _joints[i].StartOffset;

            prvPnt = nxtPnt;
        }

        return prvPnt;
    }

    public float Distance(Vector3 target, float[] angs) 
    {
        Vector3 pnt = ForwardKinematics(angs);
        return Vector3.Distance(pnt, target);
    }

    public float PartialGradient(Vector3 trg, float[] angs, int i) 
    {
        float angle = angs[i];

        float f_x = Distance(trg, angs);

        angs[i] += _samplingDistance;
        float f_x_plus_d = Distance(trg, angs);

        float gradient = (f_x_plus_d - f_x) / _samplingDistance;
        angs[i] = angle;

        return gradient;
    }

    public void InverseKinematics(Vector3 trg, float[] angs) 
    {
        for(int i = 0; i < _joints.Count; i++) 
        {
            float gradient = PartialGradient(trg, angs, i);
            angs[i] -= _learningRate * gradient;

            Debug.Log(gradient);
        }
    }
}
