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
        
        [SerializeField] private NPCAnimatorController animatorController;
        public EnpcState CurrentState {get; private set;}

        [SerializeField] private Transform[] waypoints;
        private int waypointIndex;

        private Node behaviorTree;

        public Vector2 CurrentWaypoint => waypoints[waypointIndex].position;
        public float Speed => speed;
        public float VisionRange => visionRange;
        public float AttackRange => attackRange;
        public Transform Player => player;

        private Rigidbody2D rb;
        private SpriteRenderer sr;
        [SerializeField] private SpawnBullet gun;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            BuildBehaviorTree();
        }

        private void Update()
        {
            behaviorTree.Tick();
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
        
        // Movement
        public void MoveTowards(Vector2 target)
        {
            Vector2 toTarget = target - rb.position;

            if (toTarget.sqrMagnitude < 0.1f)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 direction = toTarget.normalized;
            rb.linearVelocity = direction * speed;
            
            Flip(rb.linearVelocity.x);
        }

        public void Attack()
        {
            // Put your attack animation or hitbox trigger here
            gun.ShotingBullet();
            Debug.Log("Manh --- NPC Attack!");
        }

        public void NextWaypoint()
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
        
        private void Flip(float velocity)
        {
            Debug.Log($"Manh --- Check velocity: {velocity}");
            sr.flipX = velocity < 0.01f;
        }
    }
}