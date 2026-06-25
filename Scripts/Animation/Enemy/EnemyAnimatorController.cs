using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class EnemyAnimatorController : MonoBehaviour
    {
      
        private Animator animator;

        private readonly int SpeedHash = Animator.StringToHash("Speed");

        private readonly int AttackHash = Animator.StringToHash("Attack");

        private static readonly int DeathHash = Animator.StringToHash("Death");

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void SetSpeed(float speed)
        {
            animator.SetFloat(SpeedHash, speed);
        }

        public void PlayAttack()
        {
            Debug.Log("1");
            animator.SetTrigger(AttackHash);
        }

        public void PlayDeath()
        {
            animator.SetTrigger(DeathHash);
        }
    }
}
