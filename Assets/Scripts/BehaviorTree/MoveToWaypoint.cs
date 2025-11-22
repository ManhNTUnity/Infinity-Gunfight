using UnityEngine;

namespace BehaviorTree
{
    public class MoveToWaypoint : Node
    {
        private NPCController npc;

        public MoveToWaypoint(NPCController npc)
        {
            this.npc = npc;
        }

        public override NodeState Tick()
        {
            Debug.Log("Manh --- MoveToWaypoint");
            npc.MoveTowards(npc.CurrentWaypoint);
            return NodeState.Running;
        }
    }
}