using UnityEngine;

namespace Constraint 
{
    public abstract class AbstractContraint
    {
        protected float _compliance;

        protected AbstractContraint(float compliance)
        {
            _compliance = compliance;
        }

        public abstract void Apply(float dt);
    }


    public class Distance : AbstractContraint
    {
        private Part _p1, _p2;
        private float _distance;

        public Distance(float compliance, float distance, Part p1, Part p2) : base(compliance) 
        {
            _p1 = p1;
            _p2 = p2;
            _distance = distance;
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
    }

    public class Target : AbstractContraint
    {
        private Part _p;
        private Vector3 _target;

        public Target(float compliance, Part part) : base(compliance)
        {
            _p = part;
            _target = _p.Position;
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
    }

    public class Collision : AbstractContraint
    {
        private Part _p;
        private SphereCollider _sharedCollider;
        private float _layer;

        public Collision(Part part, float layer, SphereCollider collider) : base(0)
        {
            _p = part;
            _layer = layer;
            _sharedCollider = collider;
        }

        public override void Apply(float dt)
        {
            Collider[] collisions = Physics.OverlapSphere(_p.Position, _p.CollisionRadius, 0);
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
    }
}