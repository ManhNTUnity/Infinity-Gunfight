using UnityEngine;

namespace BehaviorTree
{
    public class WaitNode : Node
    {
        private float waitTime;
        private float startTime;

        public WaitNode(float waitTime)
        {
            this.waitTime = waitTime;
        }

        public override NodeState Tick()
        {
            if (_state != NodeState.Running)
            {
                startTime = Time.time;
                _state = NodeState.Running; 
            }

            if (!(Time.time - startTime >= waitTime)) return _state;
            
            _state = NodeState.Ready; 
            return NodeState.Success;

        }
    }
}