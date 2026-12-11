using UnityEngine;
using Constraint;

public class FootControl
{
    private TargetConstraint _footTarget;
    private BodyData _bodyData;
    private FootState _state;

    private Vector3 _rest;
    private float _range;

    public FootControl(TargetConstraint footTarget, BodyData bodyData, float range) 
    {
        _footTarget = footTarget;
        _bodyData = bodyData;
        _range = range;

        _rest = Quaternion.Inverse(_bodyData.Rotation) * (_footTarget.Target - _bodyData.Center);

        _state = FootState.Planted;
    }

    public void Update() 
    {
        switch (_state) 
        {
            case FootState.Planted:

                if (OutOfRange())
                    _state = FootState.Stepping;

                break;

            case FootState.Stepping:

                _footTarget.Target = (_bodyData.Rotation * _rest) + _bodyData.Center;

                _state = FootState.Planted;

                break;
        }
    }

    private bool OutOfRange()
    {
        Vector3 localTarget = Quaternion.Inverse(_bodyData.Rotation) * (_footTarget.Target - _bodyData.Center);

        return (localTarget - _rest).magnitude > _range;
    }

    public enum FootState 
    {
        Planted,
        Stepping
    }
}
