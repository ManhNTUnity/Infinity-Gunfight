using System.Collections.Generic;

namespace BehaviorTree
{
    public class Selector : Node
    {
        private List<Node> nodes;

        public Selector(List<Node> nodes) => this.nodes = nodes;

        public override NodeState Tick()
        {
            foreach (var node in nodes)
            {
                switch (node.Tick())
                {
                    case NodeState.Success:
                        _state = NodeState.Success;
                        return _state;
                    case NodeState.Running:
                        _state = NodeState.Running;
                        return _state;
                }
            }

            _state = NodeState.Failure;
            return _state;
        }
    }
}