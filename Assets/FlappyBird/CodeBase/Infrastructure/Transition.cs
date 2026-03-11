namespace FlappyBird.CodeBase.Infrastructure
{
    public abstract class Transition
    {
        protected State _targetState;
        protected bool NeedTransit;
        
        public void DisableTransit()
        {
            NeedTransit = false;
        }

        public bool IsNeedTransit => NeedTransit;
        public State TargetState => _targetState;
    }
}