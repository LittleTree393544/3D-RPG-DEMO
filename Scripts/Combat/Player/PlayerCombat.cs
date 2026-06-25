using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField]
        private WeaponCollider weaponCollider;

        public Action OnAttackFinished;

        private PlayerAnimatorController animatorController;

        private void Awake()
        {
            animatorController =
                GetComponent<PlayerAnimatorController>();
        }

        public void Attack()
        {
            animatorController.PlayAttack();
        }

        public void EnableDamage()
        {
            weaponCollider.EnableDamage();
        }

        public void DisableDamage()
        {
            weaponCollider.DisableDamage();
        }

        public void AttackFinished()
        {
            DisableDamage();

            OnAttackFinished?.Invoke();
        }

    }
}
