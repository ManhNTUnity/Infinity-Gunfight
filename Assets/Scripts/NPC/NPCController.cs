using UnityEngine;
using System.Collections.Generic;

namespace BehaviorTree
{
    public class NPCController : MonoBehaviour
    {
        public Transform player;
        public float visionRange = 5f;
        public float attackRange = 5f;
        public float speed = 2f;

        public Transform[] waypoints;
        private int waypointIndex;

        private Node behaviorTree;

        public Vector2 CurrentWaypoint => waypoints[waypointIndex].position;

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

        // Movement
        public void MoveTowards(Vector2 target)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target,
                speed * Time.deltaTime
            );
        }

        public void Attack()
        {
            // Put your attack animation or hitbox trigger here
            Debug.Log("Manh --- NPC Attack!");
        }

        public void NextWaypoint()
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
    }
}