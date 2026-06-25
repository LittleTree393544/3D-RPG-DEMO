using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class TargetSystem : MonoBehaviour
    {
        public EnemyController CurrentTarget
        {
            get;
            private set;
        }

        private EnemyController[] enemies;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                LockNearestTarget();
            }
        }

        private void LockNearestTarget()
        {
            enemies =
                FindObjectsOfType<EnemyController>();

            float nearestDistance =
                Mathf.Infinity;

            EnemyController nearest =
                null;

            foreach (EnemyController enemy in enemies)
            {
                float distance =
                    Vector3.Distance(
                        transform.position,
                        enemy.transform.position);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;

                    nearest = enemy;
                }
            }

            CurrentTarget = nearest;
        }
    }
}


