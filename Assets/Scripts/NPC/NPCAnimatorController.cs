using BehaviorTree;
using UnityEngine;

namespace NPC
{
    public class NPCAnimatorController : MonoBehaviour
    {
        [SerializeField] private NPCController npc;
        
        private Animator animator;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (npc.CurrentState != EnpcState.Running) return;
            Debug.Log("Manh --- Check animation state");
            var isRunning = npc.CurrentState == EnpcState.Running;
            animator.SetBool("move",isRunning);
        }
    }
}