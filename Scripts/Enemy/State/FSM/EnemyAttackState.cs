using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class EnemyAttackState : EnemyState
    {
        private float attackTimer;

        private const float AttackInterval = 2f;

        public EnemyAttackState(
            EnemyController enemy)
            : base(enemy)
        {
        }

        public override void Enter()
        {
            enemy.StopMove();

            attackTimer = AttackInterval;

            enemy.PlayAttack();
        }

        public override void Update()
        {
            enemy.LookAtPlayer();

            attackTimer += Time.deltaTime;

            if (attackTimer >= AttackInterval)
            {
                attackTimer = 0f;
                Debug.Log("攻击");
                enemy.PlayAttack();
            }

            if (enemy.OutAttackRange())
            {
                Debug.Log("追击");
                enemy.ChangeState(
                    enemy.StateMachine.ChaseState);
            }
        }

        public override void Exit()
        {
            enemy.ResumeMove();
        }
    }
}
