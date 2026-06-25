using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class EnemyCombat : MonoBehaviour
    {
        [SerializeField]
        private int damage = 10;

        [SerializeField]
        private float attackRadius = 3f;

        [SerializeField]
        private LayerMask targetLayer;

        public void Attack()
        {
            Collider[] hits =
                Physics.OverlapSphere(
                    transform.position,
                    attackRadius,
                    targetLayer);

            foreach (Collider hit in hits)
            {
                IDamageable target =
                    hit.GetComponent<IDamageable>();

                if (target != null)
                {
                    target.TakeDamage(damage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                transform.position,
                attackRadius);
        }
    }
}
