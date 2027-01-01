namespace BipedRL.Game
{
    /// <summary>The player chooses what to play. There is no run in this state.</summary>
    public sealed class MainMenuState : IGameState
    {
        private readonly ILevel level;

        public MainMenuState(ILevel level)
        {
            this.level = level;
        }

        public void Enter()
        {
            level.EndRun();
        }

        public void Tick()
        {
        }

        public void Exit()
        {
        }
    }
}
