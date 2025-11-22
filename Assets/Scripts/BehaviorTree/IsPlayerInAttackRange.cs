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
            float dist = Vector2.Distance(npc.transform.position, npc.player.position);

            if (dist <= npc.attackRange)
                return _state = NodeState.Success;

            return _state = NodeState.Failure;
        }
    }

}