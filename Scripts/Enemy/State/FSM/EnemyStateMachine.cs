using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///敌人状态机
    ///</summary>
    public class EnemyStateMachine
    {
        public StateMachine FSM { get; private set; }

        public EnemyIdleState IdleState { get; private set; }

        public EnemyChaseState ChaseState { get; private set; }

        public EnemyAttackState AttackState { get; private set; }

        public EnemyStateMachine(EnemyController enemy)
        {
            FSM = new StateMachine();

            IdleState = new EnemyIdleState(enemy);

            ChaseState = new EnemyChaseState(enemy);

            AttackState = new EnemyAttackState(enemy);
        }
    }
}
