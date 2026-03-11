using System.Collections.Generic;
using FlappyBird.CodeBase.Infrastructure.Transitions;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class MenuLoopState : State
    {
        public MenuLoopState(LoadGameTransition loadGameTransition)
        {
            Transitions = new List<Transition>();
            Transitions.Add(loadGameTransition);
        }
    }
}