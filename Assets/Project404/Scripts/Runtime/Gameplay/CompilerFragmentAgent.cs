using Project404.Runtime.Core;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class CompilerFragmentAgent : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.8f;
        [SerializeField] private float stoppingDistance = 1.75f;
        [SerializeField] private float contactStressPerSecond = 12f;

        private Transform chaseTarget;
        private EnemyDirector enemyDirector;
        private MentalStateSystem mentalStateSystem;

        private void Awake()
        {
            enemyDirector = FindAnyObjectByType<EnemyDirector>();
            mentalStateSystem = FindAnyObjectByType<MentalStateSystem>();
        }

        private void OnEnable()
        {
            enemyDirector ??= FindAnyObjectByType<EnemyDirector>();
            enemyDirector?.Register(this);
        }

        private void OnDisable()
        {
            enemyDirector?.Unregister(this);
        }

        private void Update()
        {
            if (chaseTarget == null)
            {
                return;
            }

            var targetPosition = chaseTarget.position;
            targetPosition.y = transform.position.y;
            var offset = targetPosition - transform.position;
            var distance = offset.magnitude;

            if (distance > stoppingDistance)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    moveSpeed * Time.deltaTime);
            }

            if (offset.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(offset.normalized, Vector3.up),
                    Time.deltaTime * 6f);
            }

            if (distance <= stoppingDistance + 0.35f)
            {
                mentalStateSystem ??= FindAnyObjectByType<MentalStateSystem>();
                mentalStateSystem?.ApplyStress(contactStressPerSecond * Time.deltaTime);
            }
        }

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
