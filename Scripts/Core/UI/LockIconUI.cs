using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class LockIconUI : MonoBehaviour
    {
        [SerializeField]
        private Transform target;

        [SerializeField]
        private Vector3 offset =
            new Vector3(0, 0.5f, 0);

        private Camera mainCamera;

        private void Start()
        {
            mainCamera = Camera.main;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            transform.position =
                target.position +
                offset;

            transform.forward =
                mainCamera.transform.forward;
        }

        public void SetTarget(
            Transform newTarget)
        {
            target = newTarget;
        }
    }
}
