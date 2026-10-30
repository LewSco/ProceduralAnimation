using System;
using Unity.Collections;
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
            float error = Vector3.Magnitude(diff) - _distance;

            if (error == 0)
                return;

            float correction = error / (_p1.InverseMass + _p2.InverseMass + _compliance / Mathf.Sqrt(dt));

        }
    }
}