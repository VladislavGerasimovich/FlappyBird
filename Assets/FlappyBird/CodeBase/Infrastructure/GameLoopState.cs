using System.Collections.Generic;
using FlappyBird.CodeBase.Infrastructure.Transitions;

namespace FlappyBird.CodeBase.Infrastructure
{
    public class GameLoopState : State
    {
        public GameLoopState(ReturnToMenuTransition returnToMenuTransition)
        {
            Transitions = new List<Transition>();
            Transitions.Add(returnToMenuTransition);
        }
    }
}