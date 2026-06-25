using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class PlayerHealthUI : MonoBehaviour
    {
        [SerializeField]
        private Health playerHealth;

        [SerializeField]
        private Image hpFill;

        private float maxHp;

        private void Start()
        {
            maxHp = playerHealth.CurrentHp;
            Debug.Log(maxHp);
        }

        private void Update()
        {
            hpFill.fillAmount = playerHealth.CurrentHp / maxHp;
            Debug.Log(hpFill.fillAmount);
        }
    }
}
