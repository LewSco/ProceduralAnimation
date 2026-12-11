using NUnit.Framework.Internal.Commands;
using UnityEngine;

namespace Constraint 
{
    public abstract class AbstractConstraint
    {
        protected float _compliance;

        protected AbstractConstraint(float compliance)
        {
            _compliance = compliance;
        }

        public abstract void Apply(float stepDelta);
        public abstract void DebugDraw();
    }


    public class DistanceConstraint : AbstractConstraint
    {
        private Part _p1, _p2;
        private float _distance;

        public DistanceConstraint(float compliance, Part p1, Part p2) : base(compliance) 
        {
            _p1 = p1;
            _p2 = p2;
            _distance = Vector3.Magnitude(p2.Position - p1.Position);
        }

        public override void Apply(float dt)
        {
            Vector3 diff = _p2.Position - _p1.Position;
            Vector3 dir = Vector3.Normalize(diff);

            float error = Vector3.Magnitude(diff) - _distance;

            if (error == 0)
                return;

            float dem = (_p1.InverseMass + _p2.InverseMass + _compliance / (dt * dt));

            if (dem == 0)
                return;

            float correction = error / dem;

            _p1.Position += dir * _p1.InverseMass * correction;
            _p2.Position -= dir * _p2.InverseMass * correction;
        }

        public override void DebugDraw()
        {
            Gizmos.DrawLine(_p1.Position, _p2.Position);
        }
    }

    public class TargetConstraint : AbstractConstraint
    {
        protected Part _p;
        protected Vector3 _target;

        public Vector3 Target 
        {
            get 
            { 
                return _target;
            }

            set
            {
                _target = value;
            } 
        }

        public TargetConstraint(float compliance, Part part, Vector3 target) : base(compliance)
        {
            _p = part;
            _target = target;
        }

        public override void Apply(float dt)
        {
            Vector3 diff = _target - _p.Position;
            Vector3 dir = Vector3.Normalize(diff);

            float error = Vector3.Magnitude(diff);

            if (error == 0)
                return;

            float dem = (_p.InverseMass + _compliance / (dt * dt));

            if (dem == 0)
                return;

            float correction = error / dem;

            _p.Position += dir * _p.InverseMass * correction;
        }

        public override void DebugDraw()
        {
            Gizmos.DrawCube(_target, Vector3.one * 0.2f);
            Gizmos.DrawLine(_p.Position, _target);
        }
    }

    public class CollisionConstraint : AbstractConstraint
    {
        private Part _p;
        private SphereCollider _sharedCollider;
        private int _layerMask;

        public CollisionConstraint(Part part, int layer, SphereCollider collider) : base(0)
        {
            _p = part;
            _layerMask = layer;
            _sharedCollider = collider;
        }

        public override void Apply(float stepDelta)
        {
            if (_p.Pinned)
                return;

            Collider[] collisions = Physics.OverlapSphere(_p.Position, _p.CollisionRadius, _layerMask);
            _sharedCollider.radius = _p.CollisionRadius;

            foreach (Collider collider in collisions) 
            {
                if (Physics.ComputePenetration(_sharedCollider, _p.Position, Quaternion.identity, 
                    collider, collider.transform.position, collider.transform.rotation, 
                    out Vector3 direction, out float distance)) 
                {
                    _p.Position += direction * distance;
                }
            }
        }

        public override void DebugDraw()
        {
            Gizmos.DrawWireSphere(_p.Position, _p.CollisionRadius);
        }
    }

    public class PoleConstraint : TargetConstraint
    {

        private Part _conA, _conB;
        private BodyData _bodyData;
        // the pole targets rest direction relative to body space
        private Vector3 _localTargetDir;
        // the a to b line direction in body space
        private Vector3 _localABDir;
        // targets rest distance from the close point on a to b
        private float _targetDist;
        

        private float _straightThreshold, _driftLimit;

        public PoleConstraint(Part joint, Part conA, Part conB, BodyData bodyData, 
            float compliance, float straightFraction, float driftAngle) : 
            base(compliance, joint, joint.Position)
        {
            _conA = conA;
            _conB = conB;
            _bodyData = bodyData;

            Vector3 currABDir = Vector3.Normalize(_conB.Position - _conA.Position);
            Vector3 bendLine = BendLine(currABDir, out Vector3 closestPoint);

            _localTargetDir = Quaternion.Inverse(_bodyData.Rotation) * bendLine.normalized;
            _localABDir = Quaternion.Inverse(_bodyData.Rotation) * currABDir;
            _targetDist = bendLine.magnitude;

            _straightThreshold = Mathf.Min((joint.Position - conA.Position).magnitude, 
                (conB.Position - joint.Position).magnitude)
                * straightFraction;

            _driftLimit = Mathf.Cos(driftAngle * Mathf.Deg2Rad);
        }

        public override void Apply(float stepDelta)
        {
            Vector3 currABDir = Vector3.Normalize(_conB.Position - _conA.Position);
            Vector3 bendLine = BendLine(currABDir, out Vector3 closestPoint);

            Vector3 abDir = _bodyData.Rotation * _localABDir;

            Vector3 targetDir = Quaternion.FromToRotation(abDir, currABDir) * (_bodyData.Rotation * _localTargetDir);


            if (bendLine.magnitude < _straightThreshold ||
                Vector3.Dot(bendLine.normalized, targetDir) < _driftLimit)
                _target = closestPoint + targetDir * _targetDist;
            else
                _target = closestPoint + bendLine.normalized * _targetDist;

            base.Apply(stepDelta);
        }

        private Vector3 ClosestPoint(Vector3 currABDir)
        {
            return _conA.Position + currABDir * Vector3.Dot(currABDir, _p.Position - _conA.Position);
        }

        private Vector3 BendLine(Vector3 currABDir, out Vector3 closestPoint)
        {
            closestPoint = ClosestPoint(currABDir);
            Vector3 bendLine = _p.Position - closestPoint;

            return bendLine;
        }

        public override void DebugDraw()
        {
            base.DebugDraw();
        }
    }

    public class BodyPinConstraint : AbstractConstraint 
    {
        private Part _p;
        private BodyData _bodyData;
        private Vector3 _pinPoint;

        public BodyPinConstraint(Part p, BodyData bodyData) : base(0) 
        {
            _p = p;
            _p.Pinned = true;

            _bodyData = bodyData;
            
            _pinPoint = Quaternion.Inverse(_bodyData.Rotation) * (_p.Position - _bodyData.Center);
        }

        public override void Apply(float stepDelta) 
        {
            _p.Position = (_bodyData.Rotation * _pinPoint) + _bodyData.Center;
        }
        public override void DebugDraw()
        {
            Gizmos.DrawWireCube(_p.Position, Vector3.one * 0.6f);
        }
    }
}