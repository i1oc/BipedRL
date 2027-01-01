using BipedRL.Commands;

namespace BipedRL.Game
{
    /// <summary>Starts a new run of the current level.</summary>
    public sealed class RestartCommand : ICommand
    {
        private readonly GameLoop loop;

        public RestartCommand(GameLoop loop)
        {
            this.loop = loop;
        }

        public void Execute()
        {
            loop.Restart();
        }
    }
}
