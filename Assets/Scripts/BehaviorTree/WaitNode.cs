using UnityEngine;

namespace BehaviorTree
{
    public class WaitNode : Node
    {
        private float waitTime;
        private float startTime;
        private bool started;

        public WaitNode(float waitTime)
        {
            this.waitTime = waitTime;
        }

        public override NodeState Tick()
        {
            if (!started)
            {
                started = true;
                startTime = Time.time;
            }

            if (Time.time - startTime >= waitTime)
            {
                started = false;
                _state = NodeState.Success;
            }
            else
            {
                _state = NodeState.Running;
            }

            return _state;
        }
    }
}