using System.Collections.Generic;
using BipedRL.Game;
using UnityEngine;
using UnityEngine.UIElements;

namespace BipedRL.UI
{
    /// <summary>
    /// Main menu: one button per level with its best score, and quit. It is only visible in
    /// the main menu state.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class MainMenu : MonoBehaviour
    {
        private readonly Dictionary<ILevel, Button> levelButtons = new Dictionary<ILevel, Button>();
        private HighScoreStore highScores;
        private VisualElement screen;

        public void Connect(GameLoop loop, IEnumerable<ILevel> levels, HighScoreStore highScoreStore)
        {
            highScores = highScoreStore;
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            screen = root.Q("screen");
            root.Q<Button>("quit").clicked += Application.Quit;

            VisualElement list = root.Q("levels");
            foreach (ILevel level in levels)
            {
                var button = new Button(() => loop.Play(level));
                button.AddToClassList("button");
                button.AddToClassList("level-button");
                list.Add(button);
                levelButtons.Add(level, button);
            }

            new StageSelector(root.Q("stages"), loop);
            loop.StateMachine.StateChanged += OnStateChanged;
        }

        private void OnStateChanged(IGameState state)
        {
            bool visible = state is MainMenuState;
            screen.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (visible)
            {
                ShowBestScores();
            }
        }

        private void ShowBestScores()
        {
            foreach (KeyValuePair<ILevel, Button> entry in levelButtons)
            {
                ILevel level = entry.Key;
                entry.Value.text = $"{level.LevelName}\n<size=70%>{level.Goal}\nBest score: {highScores.Best(level.LevelName)}</size>";
            }
        }
    }
}
