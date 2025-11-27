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
            if (npc.IsReadyToShoot())
            {
                npc.Attack();
                return NodeState.Running;
            }

            if (npc.Gun.IsReloading)
            {
                return NodeState.Running;
            }
            return _state = NodeState.Failure;
        }
    }

}