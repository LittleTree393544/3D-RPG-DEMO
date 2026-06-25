using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public abstract class EnemyState : IState
    {
        protected EnemyController enemy;

        public EnemyState(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        public virtual void Enter()
        {

        }

        public virtual void Update()
        {

        }

        public virtual void Exit()
        {

        }
    }
}
