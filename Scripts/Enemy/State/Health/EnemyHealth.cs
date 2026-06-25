using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class EnemyHealth : Health
    {
        private EnemyAnimatorController animatorController;

        private void Start()
        {
            animatorController = GetComponent<EnemyAnimatorController>();

            OnDead += HandleDeath;
        }


        private void HandleDeath()
        {
            EnemyController enemy = GetComponent<EnemyController>();

            enemy.SetDead();

            animatorController.PlayDeath();

            StartCoroutine(DestroyDelay());
        }

        private IEnumerator DestroyDelay()
        {
            yield return new WaitForSeconds(8f);

            Destroy(gameObject);
        }
    }
}
