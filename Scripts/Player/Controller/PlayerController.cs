using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns
{
    ///<summary>
    ///角色控制器
    ///</summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("移动")]
        [SerializeField] private float walkSpeed = 3f;

        [Header("奔跑")]
        [SerializeField]
        private float runSpeed = 8f;

        [Header("旋转")]
        [SerializeField] private float rotationSpeed = 10f;

        [Header("翻滚")]
        [SerializeField]
        private float rollSpeed = 10f;

        [SerializeField]
        private Transform cameraRoot;


        [SerializeField]
        private float gravity = -20f;

        public Vector3 MoveInput { get; private set; }
        public bool IsMoving { get; private set; }
        public PlayerCombat Combat { get; private set; }
        public PlayerAnimatorController AnimatorController { get; private set; }

        public bool IsRunning { get; private set; }

        public TargetLock TargetLock { get; private set; }

        public CharacterController controller;

        private Vector2 moveInput;

        private PlayerStateMachine stateMachine;

        private bool isDead;

        private Vector3 rollDirection;

        private float verticalVelocity;
        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            Combat = GetComponent<PlayerCombat>();
            AnimatorController = GetComponent<PlayerAnimatorController>();
            TargetLock = GetComponent<TargetLock>();
        }

        private void Start()
        {
            stateMachine = new PlayerStateMachine(this);
            stateMachine.FSM.ChangeState(stateMachine.IdleState);

            PlayerHealth health = GetComponent<PlayerHealth>();

            health.OnDead += () =>
            {
                isDead = true;
            };
        }

        private void Update()
        {
            if (isDead)
            {
                return;
            }

            ReadInput();

            stateMachine.FSM.Update();

            ApplyGravity();
        }

        private void ReadInput()
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");

            MoveInput = new Vector3(
                moveInput.x,
                0f,
                moveInput.y);

            IsMoving = MoveInput.sqrMagnitude > 0.01f;

            IsRunning = Input.GetKey(KeyCode.LeftShift);

            if (Input.GetMouseButtonDown(0))
            {
                stateMachine.FSM.ChangeState(
                    stateMachine.AttackState);
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                stateMachine.FSM.ChangeState(
                    stateMachine.RollState);
            }

        }

        /// <summary>
        /// 处理角色移动（基于世界坐标系）
        /// </summary>
        public void HandleMove()
        {
            if (TargetLock != null &&
       TargetLock.IsLocked)
            {
                HandleLockMove();
                return;
            }

            float currentSpeed =
                IsRunning ? runSpeed : walkSpeed;

            Vector3 cameraForward =
                cameraRoot.forward;

            Vector3 cameraRight =
                cameraRoot.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 moveDirection =
                cameraForward * MoveInput.z +
                cameraRight * MoveInput.x;

            moveDirection.Normalize();

            controller.Move(
                moveDirection *
                currentSpeed *
                Time.deltaTime);

            if (IsMoving)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(
                        moveDirection);

                transform.rotation =
                    Quaternion.Slerp(
                        transform.rotation,
                        targetRotation,
                        rotationSpeed *
                        Time.deltaTime);
            }

            float moveAmount =
                MoveInput.magnitude;

            float speed = 0f;

            if (moveAmount > 0.1f)
            {
                speed =
                    IsRunning ? 2f : 1f;
            }

            AnimatorController.SetSpeed(speed);
        }

        /// <summary>
        /// 停止角色移动
        /// </summary>
        public void StopMove()
        {
            AnimatorController.SetSpeed(0f);
        }

        public void SetInvincible(bool value)
        {
            PlayerHealth health = GetComponent<PlayerHealth>();

            health.SetInvincible(value);
        }

        public void ApplyGravity()
        {
            if (controller.isGrounded)
            {
                verticalVelocity = -2f;
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            controller.Move(
                Vector3.up *
                verticalVelocity *
                Time.deltaTime);
        }

        public void FaceLockTarget()
        {
            if (!TargetLock.IsLocked)
            {
                return;
            }

            if (TargetLock.CurrentTarget == null)
            {
                return;
            }

            Vector3 direction =
                TargetLock.CurrentTarget.position -
                transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.01f)
            {
                return;
            }

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed *
                    Time.deltaTime *
                    2f);
        }

        private void HandleLockMove()
        {
            float currentSpeed =
                IsRunning ? runSpeed : walkSpeed;

            Vector3 cameraForward =
                cameraRoot.forward;

            Vector3 cameraRight =
                cameraRoot.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 moveDirection =
                cameraForward * MoveInput.z +
                cameraRight * MoveInput.x;

            controller.Move(
                moveDirection *
                currentSpeed *
                Time.deltaTime);

            // 始终面向锁定目标
            FaceLockTarget();

            float moveAmount =
                MoveInput.magnitude;

            float speed = 0f;

            if (moveAmount > 0.1f)
            {
                speed =
                    IsRunning ? 2f : 1f;
            }

            AnimatorController.SetSpeed(speed);
        }
    }
}
