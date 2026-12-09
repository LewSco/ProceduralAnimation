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


    public class Distance : AbstractConstraint
    {
        private Part _p1, _p2;
        private float _distance;

        public Distance(float compliance, Part p1, Part p2) : base(compliance) 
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

    public class Target : AbstractConstraint
    {
        protected Part _p;
        protected Vector3 _target;

        public Target(float compliance, Part part, Vector3 target) : base(compliance)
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

    public class Collision : AbstractConstraint
    {
        private Part _p;
        private SphereCollider _sharedCollider;
        private int _layerMask;

        public Collision(Part part, int layer, SphereCollider collider) : base(0)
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

    public class Pole : Target
    {

        private Part _conA, _conB;
        private BodyData _bodyData;

        private Vector3 _localDir;
        private float _dist;

        private float _straightThreshold, _driftLimit;

        public Pole(Part joint, Part conA, Part conB, BodyData bodyOri, 
            float compliance, float straightfraction, float driftAngle) : 
            base(compliance, joint, Vector3.zero)
        {
            _conA = conA;
            _conB = conB;
            _bodyData = bodyOri;

            Vector3 offset = Offset(out Vector3 closestPoint);

            _localDir = Quaternion.Inverse(_bodyData.Rotation) * offset.normalized;
            _dist = offset.magnitude;

            _straightThreshold = Mathf.Min((joint.Position - conA.Position).magnitude, 
                (conB.Position - joint.Position).magnitude) 
                * straightfraction;
            _driftLimit = Mathf.Cos(driftAngle * Mathf.Deg2Rad);
        }

        private Vector3 ClosestPoint()
        {
            Vector3 dir = Vector3.Normalize(_conB.Position - _conA.Position);
            return _conA.Position + dir * Vector3.Dot(dir, _p.Position - _conA.Position);
        }

        private Vector3 Offset(out Vector3 closestPoint) 
        {
            closestPoint = ClosestPoint();
            Vector3 offset = _p.Position - closestPoint;

            return offset;
        }

        public override void Apply(float stepDelta)
        {
            Vector3 offset = Offset(out Vector3 closestPoint);

            Vector3 dir = Vector3.Normalize(_conB.Position - _conA.Position);

            Vector3 restWorldDir = _bodyData.Rotation * _localDir;
            float leanDif = Vector3.Dot(restWorldDir, dir);
            Vector3 worldDir = (restWorldDir - dir * leanDif).normalized;

            if (offset.magnitude < _straightThreshold ||
                Vector3.Dot(offset.normalized, worldDir) < _driftLimit)
                _target = closestPoint + worldDir * _dist;
            else
                _target = closestPoint + offset.normalized * _dist;

            base.Apply(stepDelta);
        }

        public override void DebugDraw()
        {
            base.DebugDraw();
        }
    }

    public class RootPin : AbstractConstraint 
    {
        private Part _p;
        private BodyData _bodyData;

        private Vector3 _pinPoint;

        public RootPin(Part p, BodyData bodyData) : base(0) 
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