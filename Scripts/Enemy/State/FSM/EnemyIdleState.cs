using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class EnemyIdleState : EnemyState
    {
        public EnemyIdleState(
            EnemyController enemy)
            : base(enemy)
        {
        }

        public override void Enter()
        {
            enemy.StopMove();
        }

        public override void Update()
        {
            if (enemy.InAttackRange())
            {
                enemy.ChangeState(enemy.StateMachine.AttackState);

                return;
            }

            if (enemy.InDetectRange())
            {
                enemy.ChangeState(
                    enemy.StateMachine.ChaseState);
            }
        }
    }
}
