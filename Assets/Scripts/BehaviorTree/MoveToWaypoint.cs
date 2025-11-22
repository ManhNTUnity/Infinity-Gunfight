using NPC;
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
            float distance = Vector2.Distance(npc.transform.position, npc.CurrentWaypoint);

            if (distance < 0.1f)
            {
                return NodeState.Success;
            }

            npc.MoveTowards(npc.CurrentWaypoint);
            npc.SetState(EnpcState.Running);
            return NodeState.Running;
        }
    }
}