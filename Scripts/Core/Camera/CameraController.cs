using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField]
        private Transform target;

        [SerializeField]
        private float mouseSensitivity = 200f;

        [SerializeField]
        private TargetLock targetLock;

        private float yaw;
        private float pitch;

        private void Start()
        {
            Cursor.lockState =
                CursorLockMode.Locked;

            yaw = transform.eulerAngles.y;
            pitch = transform.eulerAngles.x;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            // 锁定目标状态
            if (targetLock != null &&
                targetLock.IsLocked &&
                targetLock.CurrentTarget != null)
            {
                HandleLockCamera();
            }
            else
            {
                HandleFreeCamera();
            }
        }

        /// <summary>
        /// 自由镜头
        /// </summary>
        private void HandleFreeCamera()
        {
            float mouseX =
                Input.GetAxis("Mouse X");

            float mouseY =
                Input.GetAxis("Mouse Y");

            yaw +=
                mouseX *
                mouseSensitivity *
                Time.deltaTime;

            pitch -=
                mouseY *
                mouseSensitivity *
                Time.deltaTime;

            pitch =
                Mathf.Clamp(
                    pitch,
                    -30f,
                    60f);

            transform.position =
                target.position;

            transform.rotation =
                Quaternion.Euler(
                    pitch,
                    yaw,
                    0f);
        }

        /// <summary>
        /// 锁定镜头
        /// </summary>
        private void HandleLockCamera()
        {
            transform.position =
                target.position;

            Vector3 direction =
                targetLock.CurrentTarget.position -
                target.position;

            direction.y = 1.5f;

            Quaternion targetRotation =
                Quaternion.LookRotation(
                    direction);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    8f * Time.deltaTime);

            Vector3 euler =
                transform.eulerAngles;

            yaw = euler.y;
            pitch = euler.x;
        }
    }
}
