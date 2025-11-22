using UnityEngine;

namespace BehaviorTree
{
    public class MoveToPlayer : Node
    {
        private NPCController npc;

        public MoveToPlayer(NPCController npc)
        {
            this.npc = npc;
        }

        public override NodeState Tick()
        {
            npc.MoveTowards(npc.player.position);
            return _state = NodeState.Running;
        }
    }
}