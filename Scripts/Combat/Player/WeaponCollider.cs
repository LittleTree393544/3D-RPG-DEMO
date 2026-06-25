using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class WeaponCollider : MonoBehaviour
    {
        [SerializeField]
        private int damage = 20;

        private bool canDamage;

        private readonly HashSet<IDamageable> hitTargets =
            new HashSet<IDamageable>();

        private void Awake()
        {
            DisableDamage();
        }

        public void EnableDamage()
        {
            canDamage = true;

            hitTargets.Clear();
        }

        public void DisableDamage()
        {
            canDamage = false;

            hitTargets.Clear();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!canDamage)
            {
                return;
            }

            if (other.transform.root ==
                transform.root)
            {
                return;
            }

            IDamageable target =
                other.GetComponentInParent<IDamageable>();

            if (target == null)
            {
                return;
            }

            if (hitTargets.Contains(target))
            {
                return;
            }

            hitTargets.Add(target);

            target.TakeDamage(damage);

        }
    }
}
