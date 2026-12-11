using System.Collections.Generic;
using UnityEngine;
using Constraint;

public class CreatureMovement : MonoBehaviour
{
    [SerializeField][Min(0)] private float _footRange;
    [SerializeField][Min(0)] private float _moveSpeed;
    [SerializeField][Min(0)] private float _rotationSpeed;
    private GameObject _target;
    private BodyControl _bodyControl;
    private List<FootControl> _footControls;

    void Start()
    {
        _footControls = new List<FootControl>();

        ProceduralBody body = GetComponent<ProceduralBody>();

        if (body == null)
            return;

        List<TargetConstraint> targets = body.BodyTargets;

        _bodyControl = new BodyControl(targets[0], targets[1], targets[2], _moveSpeed, _rotationSpeed);

        foreach (TargetConstraint target in body.FootTargets)
            _footControls.Add(new(target, body.Data, _footRange));

        _target = new GameObject("Target");
        _target.transform.position = body.Data.Center;
    }

    void FixedUpdate()
    {
        _bodyControl.SetGoal(_target.transform.position);

        _bodyControl.Update();

        foreach (FootControl foot in _footControls)
            foot.Update();
    }
}
