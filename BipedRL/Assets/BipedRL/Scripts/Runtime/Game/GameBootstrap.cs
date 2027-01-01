using BipedRL.UI;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Creates the game loop and gives each object of the scene what it needs. It replaces
    /// singletons: every dependency is passed here, in plain sight.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Tooltip("Levels of the game, in the order of the menu.")]
        [SerializeField] private LevelController[] levels;

        [SerializeField] private MainMenu mainMenu;
        [SerializeField] private Hud hud;
        [SerializeField] private PushArrow pushArrow;
        [SerializeField] private PlayerInputHandler playerInput;
        [SerializeField] private FollowCamera followCamera;

        [Tooltip("Seconds between choosing to play and the start of the run.")]
        [Min(0f)]
        [SerializeField] private float countdown = 3f;

        private readonly HighScoreStore highScores = new HighScoreStore();
        private GameLoop loop;

        // In Start, once every object of the scene is awake and the UI documents are loaded.
        private void Start()
        {
            loop = new GameLoop(countdown);

            // Before the UI, so the best score it shows already includes this run.
            loop.StateMachine.StateChanged += SaveScore;
            mainMenu.Connect(loop, levels, highScores);
            hud.Connect(loop, highScores);
            playerInput.Connect(loop);
            followCamera.Connect(loop);
            foreach (LevelController level in levels)
            {
                hud.Watch(level);
                pushArrow.Watch(level);
            }

            loop.Start();
        }

        private void Update()
        {
            loop.StateMachine.Tick();
        }

        private void SaveScore(IGameState state)
        {
            if (state is WonState || state is FailedState)
            {
                highScores.Submit(loop.Level.LevelName, loop.Level.Score);
            }
        }
    }
}
