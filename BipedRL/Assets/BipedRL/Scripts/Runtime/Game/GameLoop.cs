using System;

namespace BipedRL.Game
{
    /// <summary>
    /// The closed game loop: it creates the states and is the only place that says which change
    /// the player can ask for in each of them. A request that makes no sense in the current
    /// state is ignored, so buttons and keys do not need to check it.
    /// </summary>
    public sealed class GameLoop
    {
        private readonly LevelSelection selection = new LevelSelection();
        private readonly IGameState mainMenu;
        private readonly IGameState ready;
        private readonly IGameState running;
        private readonly IGameState paused;
        private readonly IGameState won;
        private readonly IGameState failed;

        public GameStateMachine StateMachine { get; } = new GameStateMachine();

        public GameLoop(float countdown)
        {
            mainMenu = new MainMenuState(selection);
            paused = new PausedState();
            won = new WonState();
            failed = new FailedState();
            running = new RunningState(StateMachine, selection, won, failed);
            ready = new ReadyState(StateMachine, selection, running, countdown);
        }

        /// <summary>Opens the main menu, the first state of the game.</summary>
        public void Start()
        {
            StateMachine.ChangeTo(mainMenu);
        }

        /// <summary>The chosen level, or null until the player chooses one.</summary>
        public ILevel Level => selection.Level;

        public TrainingStage Stage => selection.Stage;

        /// <summary>Observer pattern: raised when the player chooses another training stage.</summary>
        public event Action StageChanged;

        public bool IsRunning => IsCurrent(running);

        /// <summary>Starts a run of the given level from the main menu.</summary>
        public void Play(ILevel level)
        {
            if (IsCurrent(mainMenu))
            {
                selection.Level = level;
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

        /// <summary>
        /// Chooses the policy that controls the robot. During a level, a new run starts with it.
        /// </summary>
        public void ChangeStage(TrainingStage stage)
        {
            if (stage == selection.Stage)
            {
                return;
            }

            selection.Stage = stage;
            StageChanged?.Invoke();
            Restart();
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
