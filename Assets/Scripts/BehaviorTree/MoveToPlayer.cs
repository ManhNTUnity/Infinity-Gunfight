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

            Vector2 npcPosition = npc.transform.position;
            Vector2 playerPosition = npc.Player.position;
            float distance = Vector2.Distance(npcPosition, playerPosition);

            float targetRadius = npc.orbitRadius; 
            float chaseThreshold = npc.chaseThreshold; 

            if (distance > targetRadius + chaseThreshold)
            {
                npc.maneuverTimer = 0f; 
                
                _repathTimer += Time.deltaTime;
                if (_repathTimer >= _repathInterval)
                {
                    npc.MoveTowards(playerPosition); 
                    _repathTimer = 0f;
                }
                return NodeState.Running;
            }

            if (distance < targetRadius - chaseThreshold)
            {
                Vector2 directionAway = (npcPosition - playerPosition).normalized;
                Vector2 evadeTarget = playerPosition + directionAway * targetRadius;
                
                npc.MoveTowards(evadeTarget);
                npc.maneuverTimer = 0f; 
                return NodeState.Running;
            }

            npc.maneuverTimer += Time.deltaTime;
            
            if (npc.maneuverTimer >= npc.maneuverDuration)
            {
                npc.currentOrbitDirection = (Random.Range(0, 2) * 2 - 1); 
                npc.maneuverTimer = 0f;
            }
            
            Vector2 toPlayer = playerPosition - npcPosition;
            
            Vector2 perpendicular = new Vector2(-toPlayer.y, toPlayer.x).normalized;
            
            Vector2 orbitDirection = perpendicular * npc.currentOrbitDirection;
            Vector2 moveTarget = npcPosition + orbitDirection; 
            
            npc.MoveTowards(moveTarget, npc.orbitSpeed); 
            
            npc.SetState(EnpcState.Running);
            return NodeState.Running;
        }
    }
}