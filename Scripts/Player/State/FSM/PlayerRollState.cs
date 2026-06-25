using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerRollState : IState
    {
        private PlayerStateMachine machine;

        private float rollTimer;

        private const float RollDuration = 0.8f;

        private Vector3 rollDirection;

        private const float RollSpeed = 8f;

        public PlayerRollState(PlayerStateMachine machine)
        {
            this.machine = machine;
        }

        public void Enter()
        {
            rollTimer = 0f;

            rollDirection =
                machine.Player.transform.forward;

            machine.Player.controller.detectCollisions = false;

            machine.Player.SetInvincible(true);

            machine.Player.AnimatorController.PlayRoll();
        }

        public void Update()
        {
            rollTimer += Time.deltaTime;

            machine.Player.controller.Move(
                rollDirection *
                RollSpeed *
                Time.deltaTime);

            if (rollTimer >= RollDuration)
            {
                machine.FSM.ChangeState(
                    machine.IdleState);
            }
        }

        public void Exit()
        {
            machine.Player.SetInvincible(false);

            machine.Player.controller.detectCollisions = true;

        }
    }
}
