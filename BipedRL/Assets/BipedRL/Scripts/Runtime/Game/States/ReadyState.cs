using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// A new run is created and a countdown gives the player time to look at the robot. The
    /// previous run is destroyed first, so every run starts from the same clean state. Physics
    /// is stopped meanwhile: an untrained robot would fall before the run starts.
    /// </summary>
    public sealed class ReadyState : IGameState
    {
        private readonly GameStateMachine stateMachine;
        private readonly LevelSelection selection;
        private readonly IGameState running;
        private readonly float countdown;
        private float previousTimeScale;

        /// <summary>Seconds until the run starts.</summary>
        public float TimeLeft { get; private set; }

        public ReadyState(GameStateMachine stateMachine, LevelSelection selection, IGameState running, float countdown)
        {
            this.stateMachine = stateMachine;
            this.selection = selection;
            this.running = running;
            this.countdown = countdown;
        }

        public void Enter()
        {
            TimeLeft = countdown;
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            selection.Level.EndRun();
            selection.Level.StartRun(selection.Stage);
        }

        public void Tick()
        {
            TimeLeft -= Time.unscaledDeltaTime;
            if (TimeLeft <= 0f)
            {
                stateMachine.ChangeTo(running);
            }
        }

        public void Exit()
        {
            Time.timeScale = previousTimeScale;
        }
    }
}
