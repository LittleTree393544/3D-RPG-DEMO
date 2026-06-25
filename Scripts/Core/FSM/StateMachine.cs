using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///状态机
    ///</summary>
    public class StateMachine 
    {
        private IState currentState;

        public void ChangeState(IState newState)
        {
            currentState?.Exit();

            currentState = newState;

            currentState?.Enter();
        }

        public void Update()
        {
            currentState?.Update();
        }

    }
}
