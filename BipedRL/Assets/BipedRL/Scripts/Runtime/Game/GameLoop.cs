namespace BipedRL.Game
{
    /// <summary>
    /// The closed game loop: it creates the states and is the only place that says which change
    /// the player can ask for in each of them. A request that makes no sense in the current
    /// state is ignored, so buttons and keys do not need to check it.
    /// </summary>
    public sealed class GameLoop
    {
        private readonly IGameState mainMenu;
        private readonly IGameState ready;
        private readonly IGameState running;
        private readonly IGameState paused;
        private readonly IGameState won;
        private readonly IGameState failed;

        public GameStateMachine StateMachine { get; } = new GameStateMachine();

        public GameLoop(ILevel level, float countdown)
        {
            mainMenu = new MainMenuState(level);
            paused = new PausedState();
            won = new WonState();
            failed = new FailedState();
            running = new RunningState(StateMachine, level, won, failed);
            ready = new ReadyState(StateMachine, level, running, countdown);
        }

        /// <summary>Opens the main menu, the first state of the game.</summary>
        public void Start()
        {
            StateMachine.ChangeTo(mainMenu);
        }

        public bool IsRunning => IsCurrent(running);

        /// <summary>Starts a run from the main menu.</summary>
        public void Play()
        {
            if (IsCurrent(mainMenu))
            {
                StateMachine.ChangeTo(ready);
            }
        }

        /// <summary>Starts a new run of the same level, whether or not the current one is over.</summary>
        public void Restart()
        {
            if (!IsCurrent(mainMenu))
            {
                StateMachine.ChangeTo(ready);
            }
        }

        public void TogglePause()
        {
            if (IsCurrent(running))
            {
                StateMachine.ChangeTo(paused);
            }
            else if (IsCurrent(paused))
            {
                StateMachine.ChangeTo(running);
            }
        }

        public void BackToMenu()
        {
            if (IsCurrent(paused) || IsCurrent(won) || IsCurrent(failed))
            {
                StateMachine.ChangeTo(mainMenu);
            }
        }

        private bool IsCurrent(IGameState state)
        {
            return StateMachine.Current == state;
        }
    }
}
