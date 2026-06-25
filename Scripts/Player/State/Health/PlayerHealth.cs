using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerHealth : Health
    {
        private PlayerAnimatorController animatorController;

        private bool isInvincible;

        private void Start()
        {
            animatorController = GetComponent<PlayerAnimatorController>();

            OnDamaged += HandleDamage;

            OnDead += HandleDeath;
        }

        public override void TakeDamage(int damage)
        {
            if (isInvincible)
            {
                return;
            }

            base.TakeDamage(damage);
        }

        private void HandleDamage()
        {
            animatorController.PlayHit();
        }

        private void HandleDeath()
        {
            animatorController.PlayDeath();
        }

        public void SetInvincible(bool value)
        {
            isInvincible = value;
        }
    }
 }
