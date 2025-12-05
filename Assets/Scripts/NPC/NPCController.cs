using System.Collections;
using System.Collections.Generic;
using BehaviorTree;
using UnityEngine;

namespace NPC
{
    public class NPCController : MonoBehaviour
    {
        [SerializeField] private Transform[] targets;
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
        
        [Header("Respawn Settings")]
        [SerializeField] private bool canRespawn = true; 
        [SerializeField] private float respawnDelay = 3f; 
        [SerializeField] private Transform respawnPoint; 
        private Vector3 originalSpawnPosition; 

        public Vector2 CurrentWaypoint => waypoints != null && waypoints.Length > 0 ? waypoints[waypointIndex].position : transform.position;
        public float Speed => speed;
        public float VisionRange => visionRange;
        public float AttackRange => attackRange;

        private Transform nearestTarget;
        public Transform Player => nearestTarget;

        private Rigidbody2D rb;
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private SpawnBullet gun;
        private EnemyHealth health;

        [Header("Maneuvering Settings")]
        [SerializeField] public float orbitRadius = 3.5f; 
        [SerializeField] public float orbitSpeed = 1.5f;  
        [SerializeField] public float maneuverDuration = 2f; 
        [SerializeField] public float chaseThreshold = 1.5f; 

        public float currentOrbitDirection = 1f; 
        public float maneuverTimer = 0f;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            health = GetComponent<EnemyHealth>();
            
            originalSpawnPosition = transform.position;
        }

        private void Start()
        {
            BuildBehaviorTree();
        }

        private void Update()
        {
            if (CurrentState == EnpcState.Dead) return;
                
            FindNearestTarget();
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
            
            var combatActions = new Selector(new List<Node> 
            { 
                attackSeq, 
                new MoveToPlayer(this)
            });
            
            // Combat selector
            var combat = new Sequence(new List<Node>
            {
                new CanSeePlayer(this),
                combatActions
            });

            // Patrol sequence
            var patrol = new Sequence(new List<Node>
            {
                new MoveToWaypoint(this),
                new WaitNode(1f),
            });

            // Root
            behaviorTree = new Selector(new List<Node> { combat, patrol });
        }

        public void SetState(EnpcState state)
        {
            if (CurrentState == state)
                return;
            
            if (CurrentState == EnpcState.Dead && state != EnpcState.Dead && state != EnpcState.Idle)
            {
                Debug.LogWarning($"{gameObject.name}: Cannot change state from Dead to {state}");
                return;
            }
            
            Debug.Log($"{gameObject.name}: State changed: {CurrentState} → {state}");
            CurrentState = state;
        }
        
        public void HandleDeath()
        {
            if (CurrentState == EnpcState.Dead)
            {
                Debug.LogWarning($"{gameObject.name}: Already in Dead state!");
                return;
            }
            
            Debug.Log($"{gameObject.name} is dying...");
            
            SetState(EnpcState.Dead);
            
            StopMoving();
            
            if (gun != null)
                gun.enabled = false;
            
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
                col.enabled = false;
            
            if (rb != null)
                rb.simulated = false;
            
            if (canRespawn)
            {
                Debug.Log($"{gameObject.name} will respawn in {respawnDelay}s");
                StartCoroutine(RespawnAfterDelay());
            }
            else
            {
                Debug.Log($"{gameObject.name} has died! Will be destroyed in 2s");
                Destroy(gameObject, 2f);
            }
        }
        
        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(respawnDelay);
            
            Debug.Log($"{gameObject.name} is respawning...");
            
            Respawn();
        }
        
        private void Respawn()
        {
            Debug.Log($"{gameObject.name} === STARTING RESPAWN SEQUENCE ===");
            
            if (respawnPoint != null)
            {
                transform.position = respawnPoint.position;
                Debug.Log($"{gameObject.name} respawned at {respawnPoint.position}");
            }
            else
            {
                transform.position = originalSpawnPosition;
                Debug.Log($"{gameObject.name} respawned at original position {originalSpawnPosition}");
            }
            
            if (health != null)
            {
                health.SetHealthToPercent(1f); 
                health.ResetDeathState(); 
                
                Debug.Log($"{gameObject.name} health restored to 100% and death state reset");
            }
            else
            {
                Debug.LogError($"{gameObject.name}: EnemyHealth component is null!");
            }
            
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = true;
                Debug.Log($"{gameObject.name} collider enabled");
            }
            
            if (rb != null)
            {
                rb.simulated = true;
                Debug.Log($"{gameObject.name} physics enabled");
            }
            
            if (gun != null)
            {
                gun.enabled = true;
                Debug.Log($"{gameObject.name} gun enabled");
            }
            
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
            
            SetState(EnpcState.Idle);
            
            BuildBehaviorTree();
            
            Debug.Log($"{gameObject.name} === RESPAWN COMPLETE ===");
        }
        
        public void MoveTowards(Vector2 target, float customSpeed = -1f, bool forceStop = true)
        {
            float actualSpeed = (customSpeed > 0) ? customSpeed : speed;
    
            Vector2 currentPos = rb.position;
            Vector2 toTarget = target - currentPos;
            float distance = toTarget.magnitude;
    
            float step = actualSpeed * Time.deltaTime;
    
            if (forceStop && distance <= step) 
            {
                rb.MovePosition(target); 
                StopMoving(); 
            }
            else
            {
                Vector2 direction = toTarget.normalized;
                rb.linearVelocity = direction * actualSpeed;
        
                Flip(rb.linearVelocity.x);
            }
        }

        public void MoveTowards(Vector2 target)
        {
            MoveTowards(target, speed, true); 
        }

        private void StopMoving()
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }

        public SpawnBullet Gun => gun;
        
        public void Attack()
        {
            if (!IsReadyToShoot()) return;
            
            gun?.NPCShooting(nearestTarget.position);
            lastShotTime = Time.time;
        }

        private void FindNearestTarget()
        {
            var minDistance = Mathf.Infinity;

            foreach (var target in targets)
            {
                var distance = Vector2.Distance(target.position, transform.position);

                if (distance >= minDistance) return;
                
                minDistance = distance;
                nearestTarget = target;
            }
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