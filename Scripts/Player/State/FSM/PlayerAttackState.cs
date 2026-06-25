using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerAttackState : IState
    {
        private PlayerStateMachine machine;

        public PlayerAttackState(PlayerStateMachine machine)
        {
            this.machine = machine;
        }

        public void Enter()
        {
            machine.Player.FaceLockTarget();

            machine.Player.Combat.OnAttackFinished += HandleAttackFinished;

            machine.Player.Combat.Attack();
        }

        public void Update()
        {
           
        }

        public void Exit()
        {
            machine.Player.Combat.OnAttackFinished -= HandleAttackFinished;
        }

        private void HandleAttackFinished()
        {
            if (machine.Player.IsMoving)
            {
                machine.FSM.ChangeState(machine.MoveState);
            }
            else
            {
                machine.FSM.ChangeState(machine.IdleState);
            }
        }

    }
}
