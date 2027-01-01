using BipedRL.Commands;

namespace BipedRL.Game
{
    /// <summary>Pauses the run, or resumes it when it is paused.</summary>
    public sealed class PauseCommand : ICommand
    {
        private readonly GameLoop loop;

        public PauseCommand(GameLoop loop)
        {
            this.loop = loop;
        }

        public void Execute()
        {
            loop.TogglePause();
        }
    }
}
