using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///接口，物体收到打击调用
    ///</summary>
    public interface IDamageable
    {
        void TakeDamage(int damage);
    }
}
