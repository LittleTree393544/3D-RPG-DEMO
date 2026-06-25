using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class EnemyChaseState : EnemyState
    {
        public EnemyChaseState(
            EnemyController enemy)
            : base(enemy)
        {
        }

        public override void Enter()
        {
            enemy.ResumeMove();
        }

        public override void Update()
        {
            if (enemy.InAttackRange())
            {
                enemy.ChangeState(
                    enemy.StateMachine.AttackState);

                return;
            }

            if (!enemy.InDetectRange())
            {
                enemy.ChangeState(
                    enemy.StateMachine.IdleState);

                return;
            }

            enemy.ChasePlayer();
        }
    }
}
