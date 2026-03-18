using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class CompilerFragmentAgent : MonoBehaviour
    {
        private Transform chaseTarget;

        public void SetChaseTarget(Transform target)
        {
            chaseTarget = target;
        }

        public void ClearTarget()
        {
            chaseTarget = null;
        }

        public Transform GetChaseTarget()
        {
            return chaseTarget;
        }
    }
}
