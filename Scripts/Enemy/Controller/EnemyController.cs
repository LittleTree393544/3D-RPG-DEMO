using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class EnemyController : MonoBehaviour
    {
        public Transform Target => target;

        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Range")]
        [SerializeField] private float detectRange = 15f;

        [SerializeField] private float attackRange = 3.5f;

        [SerializeField] private float attackExitBuffer = 1f;

        private NavMeshAgent agent;

        private EnemyCombat combat;

        private EnemyAnimatorController animatorController;

        private EnemyHealth health;

        public EnemyStateMachine StateMachine { get; private set; }

        private bool isDead;

        private PlayerHealth playerHealth;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();

            combat = GetComponent<EnemyCombat>();

            animatorController = GetComponent<EnemyAnimatorController>();

            health = GetComponent<EnemyHealth>();

            playerHealth = target.GetComponent<PlayerHealth>();

        }

        private void Start()
        {
            StateMachine = new EnemyStateMachine(this);

            ChangeState(StateMachine.IdleState);

        }

        private void Update()
        {
            if(isDead)
            {
                return;
            }
            Debug.Log("shiw");
            StateMachine.FSM.Update();

            animatorController.SetSpeed(
                agent.velocity.magnitude);
        }

        public float DistanceToPlayer()
        {
            return Vector3.Distance(
                transform.position,
                target.position);
        }

        public bool InDetectRange()
        {
            if (playerHealth.IsDead)
            {
                return false;
            }

            return DistanceToPlayer() <= detectRange;
        }

        public bool InAttackRange()
        {
            if (playerHealth.IsDead)
            {
                return false;
            }

            return DistanceToPlayer() <= attackRange;
        }

        public bool OutAttackRange()
        {
            return DistanceToPlayer()
                > attackRange + attackExitBuffer;
        }

        public void ChasePlayer()
        {
            agent.SetDestination(target.position);
        }

        public void StopMove()
        {
            agent.ResetPath();

            agent.isStopped = true;
        }

        public void ResumeMove()
        {
            agent.isStopped = false;
        }

        public void LookAtPlayer()
        {
            Vector3 direction =
                target.position -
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
                    10f * Time.deltaTime);
        }

        public void PlayAttack()
        {
            animatorController.PlayAttack();
        }

        public void DealDamage()
        {
            combat.Attack();
        }

        public void ChangeState(IState state)
        {
            StateMachine.FSM.ChangeState(state);
        }

        public void SetDead()
        {
            isDead = true;
        }
    }
}
