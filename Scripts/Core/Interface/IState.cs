using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public interface IState
    {
        void Enter();

        void Update();

        void Exit();
    }
}
