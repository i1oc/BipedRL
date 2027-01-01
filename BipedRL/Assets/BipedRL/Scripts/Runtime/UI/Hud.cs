using BipedRL.Commands;
using BipedRL.Game;
using BipedRL.Pushes;
using UnityEngine;
using UnityEngine.UIElements;

namespace BipedRL.UI
{
    /// <summary>
    /// What the player sees over any level. It follows the game state to show one panel at a time
    /// and turns button clicks into requests to the game loop; it holds no game rules.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class Hud : MonoBehaviour
    {
        private GameLoop loop;
        private HighScoreStore highScores;

        private VisualElement screen;
        private VisualElement pausePanel;
        private VisualElement resultPanel;
        private Label timeLabel;
        private Label progressLabel;
        private Label scoreLabel;
        private Label countdownLabel;
        private Label lastPushLabel;
        private Label resultTitle;
        private Label resultSummary;

        public void Connect(GameLoop gameLoop, HighScoreStore highScoreStore)
        {
            loop = gameLoop;
            highScores = highScoreStore;

            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            screen = root.Q("screen");
            pausePanel = root.Q("pause");
            resultPanel = root.Q("result");
            timeLabel = root.Q<Label>("time");
            progressLabel = root.Q<Label>("progress");
            scoreLabel = root.Q<Label>("score");
            countdownLabel = root.Q<Label>("countdown");
            lastPushLabel = root.Q<Label>("last-push");
            resultTitle = root.Q<Label>("result-title");
            resultSummary = root.Q<Label>("result-summary");

            // The same commands the keys use.
            ICommand restart = new RestartCommand(loop);
            ICommand pause = new PauseCommand(loop);
            root.Q<Button>("play-again").clicked += restart.Execute;
            root.Q<Button>("pause-restart").clicked += restart.Execute;
            root.Q<Button>("pause-button").clicked += pause.Execute;
            root.Q<Button>("resume").clicked += pause.Execute;
            root.Q<Button>("pause-menu").clicked += loop.BackToMenu;
            root.Q<Button>("result-menu").clicked += loop.BackToMenu;

            new StageSelector(root.Q("stages"), loop);
            loop.StateMachine.StateChanged += OnStateChanged;
        }

        /// <summary>Shows the pushes of a level. Called once for each level.</summary>
        public void Watch(ILevel level)
        {
            level.RunStarted += ClearLastPush;
            level.OpponentPushed += OnOpponentPushed;
            level.PlayerPushed += OnPlayerPushed;
        }

        private void Update()
        {
            ILevel level = loop?.Level;
            if (level == null)
            {
                return;
            }

            timeLabel.text = $"{level.TimeLeft:0.0} s";
            progressLabel.text = level.Progress;
            scoreLabel.text = $"{level.Score} points";
            if (loop.StateMachine.Current is ReadyState ready)
            {
                countdownLabel.text = Mathf.CeilToInt(ready.TimeLeft).ToString();
            }
        }

        private void OnStateChanged(IGameState state)
        {
            bool finished = state is WonState || state is FailedState;
            Show(screen, !(state is MainMenuState));
            Show(countdownLabel, state is ReadyState);
            Show(pausePanel, state is PausedState);
            Show(resultPanel, finished);

            if (finished)
            {
                ILevel level = loop.Level;
                resultTitle.text = state is WonState ? "You won!" : "You lost";
                resultSummary.text = $"{level.RunTime:0.0} s, {level.Progress}\n" +
                                     $"{level.Score} points, best {highScores.Best(level.LevelName)}";
            }
        }

        private void ClearLastPush()
        {
            lastPushLabel.text = string.Empty;
        }

        private void OnOpponentPushed(PushCommand push)
        {
            lastPushLabel.text = $"Opponent push: {push.Velocity.magnitude:0.0} m/s";
        }

        private void OnPlayerPushed(PushCommand push)
        {
            lastPushLabel.text = $"Your push: {push.Velocity.magnitude:0.0} m/s";
        }

        private static void Show(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
