using UnityEngine;

namespace BehaviorTree
{
    public class CanSeePlayer : Node
    {
        private NPCController npc;

        public CanSeePlayer(NPCController npc)
        {
            this.npc = npc;
        }

        public override NodeState Tick()
        {
            float dist = Vector2.Distance(npc.transform.position, npc.player.position);

            if (dist <= npc.visionRange)
                return _state = NodeState.Success;

            return _state = NodeState.Failure;
        }
    }
}