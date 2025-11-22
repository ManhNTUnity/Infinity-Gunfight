using NPC;

namespace BehaviorTree
{
    public class NextWaypoint : Node
    {
        private NPCController npc;

        public NextWaypoint(NPCController npc)
        {
            this.npc = npc;
        }

        public override NodeState Tick()
        {
            npc.NextWaypoint();
            return NodeState.Success;
        }
    }

}