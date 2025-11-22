using NPC;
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
            float distance = Vector2.Distance(npc.transform.position, npc.Player.position);

            if (distance < npc.AttackRange * 0.9f)
            {
                return NodeState.Success;
            }

            npc.MoveTowards(npc.Player.position);
            npc.SetState(EnpcState.Running);
            return NodeState.Running;
        }
    }
}