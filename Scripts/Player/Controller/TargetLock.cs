using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class TargetLock : MonoBehaviour
    {
        [SerializeField]
        private float lockDistance = 15f;

        [SerializeField]
        private LockIconUI lockIconPrefab;

        private LockIconUI currentIcon;
        public Transform CurrentTarget
        {
            get;
            private set;
        }

        public bool IsLocked
        {
            get;
            private set;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(2))
            {
                ToggleLock();
            }
        }

        private void ToggleLock()
        {
            if (IsLocked)
            {
                Unlock();

                return;
            }

            LockNearestTarget();
        }

        private void Unlock()
        {
            CurrentTarget = null;

            IsLocked = false;

            if (currentIcon != null)
            {
                Destroy(currentIcon.gameObject);
            }
        }

        private void LockNearestTarget()
        {
            EnemyController[] enemies =
                FindObjectsOfType<EnemyController>();

            float closestDistance = lockDistance;

            Transform nearestTarget = null;

            foreach (EnemyController enemy in enemies)
            {
                Health health =
                    enemy.GetComponent<Health>();

                if (health != null &&
                    health.IsDead)
                {
                    continue;
                }

                float distance =
                    Vector3.Distance(
                        transform.position,
                        enemy.transform.position);

                if (distance < closestDistance)
                {
                    closestDistance = distance;

                    nearestTarget = enemy.transform;
                    Debug.Log(nearestTarget);
                }
            }

            if (nearestTarget != null)
            {
                CurrentTarget = nearestTarget;

                IsLocked = true;

                Transform lockPoint =
    CurrentTarget.GetComponentInChildren<LockPoint>()
    ?.transform;

                Debug.Log(lockPoint);

                currentIcon =
                    Instantiate(
                        lockIconPrefab);

                currentIcon.SetTarget(lockPoint);
            }
        }
    }
}
