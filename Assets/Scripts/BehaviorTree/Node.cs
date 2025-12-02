namespace BehaviorTree
{
    public enum NodeState { Success, Failure, Running, Ready }

    public abstract class Node
    {
        protected NodeState _state;

        public NodeState State => _state;

        public abstract NodeState Tick();
    }
}