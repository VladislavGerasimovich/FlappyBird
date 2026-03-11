using System.Collections.Generic;

namespace FlappyBird.CodeBase.Infrastructure
{
    public abstract class State
    {
        protected List<Transition> Transitions;

        public virtual void Enter()
        {
            foreach (var transition in Transitions)
                transition.DisableTransit();
        }

        public virtual void Exit()
        {
            foreach (var transition in Transitions)
                transition.DisableTransit();
        }

        public State GetNextState()
        {
            foreach (var transition in Transitions)
            {
                if (transition.IsNeedTransit)
                    return transition.TargetState;
            }

            return null;
        }
    }
}