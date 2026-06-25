using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerMoveState : IState
    {
        private PlayerStateMachine machine;

        public PlayerMoveState(PlayerStateMachine machine)
        {
            this.machine = machine;
        }

        public void Enter()
        {

        }

        public void Update()
        {
            machine.Player.HandleMove();
            machine.Player.FaceLockTarget();

            if (!machine.Player.IsMoving)
            {
                machine.FSM.ChangeState(machine.IdleState);
            }
        }

        public void Exit()
        {

        }

    }
}
