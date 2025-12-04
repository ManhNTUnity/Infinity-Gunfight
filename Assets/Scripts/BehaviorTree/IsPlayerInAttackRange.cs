using NPC;
using UnityEngine;

namespace BehaviorTree
{
    public class IsPlayerInAttackRange : Node
    {
        private NPCController npc;

        public IsPlayerInAttackRange(NPCController npc)
        {
            this.npc = npc;
        }

        public override NodeState Tick()
        {
            if (!npc.Player) return _state = NodeState.Failure;
            
            float dist = Vector2.Distance(npc.transform.position, npc.Player.position);

            if (dist <= npc.AttackRange)
                return _state = NodeState.Success;

            return _state = NodeState.Failure;
        }
    }

}