using System.Collections.Generic;
using BipedRL.Game;
using UnityEngine.UIElements;

namespace BipedRL.UI
{
    /// <summary>
    /// A row of buttons to choose the training stage of the robot. The main menu and the HUD
    /// each show one.
    /// </summary>
    public sealed class StageSelector
    {
        private const string SelectedClass = "stage-button--selected";

        private static readonly Dictionary<TrainingStage, string> Names = new Dictionary<TrainingStage, string>
        {
            { TrainingStage.Untrained, "Untrained" },
            { TrainingStage.PartiallyTrained, "Partially trained" },
            { TrainingStage.Trained, "Trained" }
        };

        private readonly Dictionary<TrainingStage, Button> buttons = new Dictionary<TrainingStage, Button>();
        private readonly GameLoop loop;

        public StageSelector(VisualElement container, GameLoop loop)
        {
            this.loop = loop;
            foreach (KeyValuePair<TrainingStage, string> entry in Names)
            {
                TrainingStage stage = entry.Key;
                var button = new Button(() => loop.ChangeStage(stage)) { text = entry.Value };
                button.AddToClassList("stage-button");
                container.Add(button);
                buttons.Add(stage, button);
            }

            loop.StageChanged += ShowSelected;
            ShowSelected();
        }

        private void ShowSelected()
        {
            foreach (KeyValuePair<TrainingStage, Button> entry in buttons)
            {
                entry.Value.EnableInClassList(SelectedClass, entry.Key == loop.Stage);
            }
        }
    }
}
