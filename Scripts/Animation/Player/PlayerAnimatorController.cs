using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///处理玩家动画播放
    ///</summary>
    public class PlayerAnimatorController : MonoBehaviour
    {
        private Animator animator;

        private readonly int SpeedHash = Animator.StringToHash("Speed");

        private readonly int AttackHash = Animator.StringToHash("Attack");

        private static readonly int HitHash = Animator.StringToHash("Hit");

        private static readonly int DeathHash = Animator.StringToHash("Death");

        private readonly int RollHash = Animator.StringToHash("Roll");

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
            animator.SetTrigger(AttackHash);
        }

        public void PlayHit()
        {
            animator.SetTrigger(HitHash);
        }

        public void PlayDeath()
        {
            animator.SetTrigger(DeathHash);
            Debug.Log("shiwang ");
        }

        public void PlayRoll()
        {
            animator.SetTrigger(RollHash);
        }
    }
}
