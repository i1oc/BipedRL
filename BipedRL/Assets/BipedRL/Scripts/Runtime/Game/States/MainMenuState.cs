namespace BipedRL.Game
{
    /// <summary>The player chooses what to play. There is no run in this state.</summary>
    public sealed class MainMenuState : IGameState
    {
        private readonly LevelSelection selection;

        public MainMenuState(LevelSelection selection)
        {
            this.selection = selection;
        }

        public void Enter()
        {
            selection.Level?.EndRun();
        }

        public void Tick()
        {
        }

        public void Exit()
        {
        }
    }
}
