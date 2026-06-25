using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private int maxHp = 100;

        public int CurrentHp { get; private set; }

        public bool IsDead { get; private set; }

        public Action OnDamaged;

        public Action OnDead;

        private void Awake()
        {
            CurrentHp = maxHp;
        }

        public virtual void TakeDamage(int damage)
        {
            if (IsDead)
            {
                return;
            }

            CurrentHp -= damage;

            OnDamaged?.Invoke();

            Debug.Log(
                $"{gameObject.name} HP : {CurrentHp}");

            if (CurrentHp <= 0)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            IsDead = true;

            OnDead?.Invoke();

        }
    }
}
