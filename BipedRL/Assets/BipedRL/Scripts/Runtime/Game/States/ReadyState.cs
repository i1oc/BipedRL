using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// A new run is created and a countdown gives the player time to look at the robot. The
    /// previous run is destroyed first, so every run starts from the same clean state.
    /// </summary>
    public sealed class ReadyState : IGameState
    {
        private readonly GameStateMachine stateMachine;
        private readonly ILevel level;
        private readonly IGameState running;
        private readonly float countdown;

        /// <summary>Seconds until the run starts.</summary>
        public float TimeLeft { get; private set; }

        public ReadyState(GameStateMachine stateMachine, ILevel level, IGameState running, float countdown)
        {
            this.stateMachine = stateMachine;
            this.level = level;
            this.running = running;
            this.countdown = countdown;
        }

        public void Enter()
        {
            TimeLeft = countdown;
            level.EndRun();
            level.StartRun();
        }

        public void Tick()
        {
            TimeLeft -= Time.deltaTime;
            if (TimeLeft <= 0f)
            {
                stateMachine.ChangeTo(running);
            }
        }

        public void Exit()
        {
        }
    }
}
