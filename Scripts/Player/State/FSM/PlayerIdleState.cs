using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerIdleState : IState
    {
        private PlayerStateMachine machine;

        public PlayerIdleState(PlayerStateMachine machine)
        {
            this.machine = machine;
        }

        public void Enter()
        {
            machine.Player.StopMove();
        }

        public void Update()
        {
            machine.Player.FaceLockTarget();

            if (machine.Player.IsMoving)
            {
                machine.FSM.ChangeState(machine.MoveState);
            }
        }

        public void Exit()
        {

        }

    }

}
