using UnityEngine;
using Constraint;

public class BodyControl
{
    private BodyData _targetBodyData;
    private Vector3 _frontRest, _backLeftRest, _backRightRest;
    private TargetConstraint _frontTarget, _backLeftTarget, _backRightTarget;

    Vector3 _goalPos;
    Quaternion _goalRot;

    float _moveSpd, _rotationSpd;

    public BodyControl(TargetConstraint frontTarget, TargetConstraint backLeftTarget, TargetConstraint backRightTarget, float moveSpd, float rotationSpd) 
    {
        _targetBodyData = new BodyData(frontTarget.Target, backLeftTarget.Target, backRightTarget.Target);

        _frontRest = Quaternion.Inverse(_targetBodyData.Rotation) * (frontTarget.Target - _targetBodyData.Center);
        _backLeftRest = Quaternion.Inverse(_targetBodyData.Rotation) * (backLeftTarget.Target - _targetBodyData.Center);
        _backRightRest = Quaternion.Inverse(_targetBodyData.Rotation) * (backRightTarget.Target - _targetBodyData.Center);

        _frontTarget = frontTarget;
        _backLeftTarget = backLeftTarget;
        _backRightTarget = backRightTarget;

        _goalPos = _targetBodyData.Center;
        _goalRot = _targetBodyData.Rotation;

        _moveSpd = moveSpd;
        _rotationSpd = rotationSpd;
    }
    
    public void Update() 
    {
        Vector3 center = _targetBodyData.Center;

        if ((_goalPos - _targetBodyData.Center).magnitude > 0.01f) 
        {
            Move(out Vector3 movedCenter);
            center = movedCenter;
        }

        if (Quaternion.Dot(_goalRot, _targetBodyData.Rotation) < 0.9999f)
            Rotate(center);

        _targetBodyData.CalculateData(_frontTarget.Target, _backLeftTarget.Target, _backRightTarget.Target);
    }

    public void SetGoal(Vector3 pos) 
    {
        pos.y = _targetBodyData.Center.y;

        if (_goalPos == pos)
            return;

        _goalPos = pos;
        _goalRot = Quaternion.LookRotation(pos - _targetBodyData.Center);
    }

    private void Move(out Vector3 movedCenter) 
    {
        movedCenter = Vector3.MoveTowards(_targetBodyData.Center, _goalPos, _moveSpd * Time.fixedDeltaTime);

        _frontTarget.Target = _targetBodyData.Rotation * _frontRest + movedCenter;
        _backLeftTarget.Target = _targetBodyData.Rotation * _backLeftRest + movedCenter;
        _backRightTarget.Target = _targetBodyData.Rotation * _backRightRest + movedCenter;
    }

    private void Rotate(Vector3 center)
    {
        Quaternion rotationDiff = Quaternion.RotateTowards(_targetBodyData.Rotation, _goalRot, _rotationSpd * Time.fixedDeltaTime);

        _frontTarget.Target = rotationDiff * _frontRest + center;
        _backLeftTarget.Target = rotationDiff * _backLeftRest + center;
        _backRightTarget.Target = rotationDiff * _backRightRest + center;
    }
}
