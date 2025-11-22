using NPC;

namespace BehaviorTree
{
    public class AttackPlayer : Node
    {
        private NPCController npc;

        public AttackPlayer(NPCController npc)
        {
            this.npc = npc;
        }

        public override NodeState Tick()
        {
            npc.Attack();
            return _state = NodeState.Success;
        }
    }

}