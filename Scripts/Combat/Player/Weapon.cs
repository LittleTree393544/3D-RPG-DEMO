using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///检测命中，造成伤害
    ///</summary>
    public class Weapon : MonoBehaviour
    {
        [SerializeField]
        private int damage = 20;

        [SerializeField]
        private float attackRadius = 1.5f;

        [SerializeField]
        private LayerMask targetLayer;

        public void Attack()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius, targetLayer);

            foreach (var hit in hits)
            {
                IDamageable target = hit.GetComponent<IDamageable>();

                if(target == null)
                {
                    Debug.Log("打不到");
                }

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
