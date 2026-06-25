using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerStateMachine 
    {
        public StateMachine FSM = new StateMachine();

        public PlayerController Player;

        public PlayerIdleState IdleState;

        public PlayerMoveState MoveState;

        public PlayerAttackState AttackState;

        public PlayerRollState RollState;
        

        public PlayerStateMachine(PlayerController player)
        {
            Player = player;

            IdleState = new PlayerIdleState(this);

            MoveState = new PlayerMoveState(this);

            AttackState = new PlayerAttackState(this);

            RollState = new PlayerRollState(this);
        }

    }
}
