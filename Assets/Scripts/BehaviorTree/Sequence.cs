using System.Collections.Generic;

namespace BehaviorTree
{
    public class Sequence : Node
    {
        private List<Node> nodes;

        public Sequence(List<Node> nodes) => this.nodes = nodes;

        public override NodeState Tick()
        {
            bool anyRunning = false;

            foreach (var node in nodes)
            {
                var state = node.Tick();

                if (state == NodeState.Failure)
                {
                    _state = NodeState.Failure;
                    return _state;
                }

                if (state == NodeState.Running)
                    anyRunning = true;
            }

            _state = anyRunning ? NodeState.Running : NodeState.Success;
            return _state;
        }
    }
}