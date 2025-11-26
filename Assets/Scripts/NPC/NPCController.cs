using System.Collections.Generic;
using BehaviorTree;
using UnityEngine;

namespace NPC
{
    public class NPCController : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float visionRange;
        [SerializeField] private float attackRange;
        [SerializeField] private float speed = 2f;
        
        // --- Attack ---
        [SerializeField] private float fireRate;
        private float lastShotTime;
        
        [SerializeField] private NPCAnimatorController animatorController;
        public EnpcState CurrentState {get; private set;}

        [SerializeField] private Transform[] waypoints;
        private int waypointIndex;

        private Node behaviorTree;

        public Vector2 CurrentWaypoint => waypoints != null && waypoints.Length > 0 ? waypoints[waypointIndex].position : transform.position;
        public float Speed => speed;
        public float VisionRange => visionRange;
        public float AttackRange => attackRange;
        public Transform Player => player;

        private Rigidbody2D rb;
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private SpawnBullet gun;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            BuildBehaviorTree();
        }

        private void Update()
        {
            behaviorTree?.Tick();
        }

        private void BuildBehaviorTree()
        {
            // Attack sequence
            var attackSeq = new Sequence(new List<Node>
            {
                new IsPlayerInAttackRange(this),
                new AttackPlayer(this)
            });

            // Chase sequence
            var chaseSeq = new Sequence(new List<Node>
            {
                new CanSeePlayer(this),
                new MoveToPlayer(this)
            });

            // Combat selector
            var combat = new Sequence(new List<Node>
            {
                new CanSeePlayer(this),
                new Selector(new List<Node> { attackSeq, chaseSeq })
            });

            // Patrol sequence
            var patrol = new Sequence(new List<Node>
            {
                new MoveToWaypoint(this),
                new WaitNode(1f),
                new NextWaypoint(this)
            });

            // Root
            behaviorTree = new Selector(new List<Node> { combat, patrol });
        }

        public void SetState(EnpcState state)
        {
            CurrentState = state;
        }
        
        public void MoveTowards(Vector2 target)
        {
            Vector2 currentPos = rb.position;
            Vector2 toTarget = target - currentPos;
            float distance = toTarget.magnitude;
            
            float step = speed * Time.deltaTime;
            
            if (distance <= step)
            {
                rb.MovePosition(target); 
                
                StopMoving(); 
            }
            else
            {
                Vector2 direction = toTarget.normalized;
                rb.linearVelocity = direction * speed;
                
                Flip(rb.linearVelocity.x);
            }
        }

        private void StopMoving()
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        public SpawnBullet Gun => gun;
        
        public void Attack()
        {
            if (!IsReadyToShoot()) return;
            
            gun?.NPCShooting(player.position);
            lastShotTime = Time.time;
        }

        public bool IsReadyToShoot()
        {
            var cooldownPassed = Time.time >= lastShotTime + fireRate;
            var notReloading = (!gun) || !gun.IsReloading;

            return cooldownPassed && notReloading;
        }

        public void NextWaypoint()
        {
            if (waypoints.Length == 0) return;
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
        
        private void Flip(float velocityX)
        {
            if (Mathf.Abs(velocityX) > 0.1f)
            {
                sr.flipX = velocityX < 0;
            }
        }

        public void FlipBodyToLookDirection(bool lookLeft)
        {
            sr.flipX = lookLeft;
        }
    }
}