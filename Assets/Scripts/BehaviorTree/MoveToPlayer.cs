using NPC;
using UnityEngine;

namespace BehaviorTree
{
    public class MoveToPlayer : Node
    {
        private NPCController npc;
        
        private float _repathTimer = 0f;
        private float _repathInterval = 0.25f; 

        public MoveToPlayer(NPCController npc)
        {
            this.npc = npc;
        }

        public override NodeState Tick()
        {
            if (npc.Player == null) return NodeState.Failure;

            float distance = Vector2.Distance(npc.transform.position, npc.Player.position);
            
            if (distance < npc.AttackRange * 0.9f)
            {
                
                return NodeState.Success;
            }

            _repathTimer += Time.deltaTime;
            if (_repathTimer >= _repathInterval)
            {
                npc.MoveTowards(npc.Player.position);
                _repathTimer = 0f;
            }

            npc.SetState(EnpcState.Running);
            return NodeState.Running;
        }
    }
}