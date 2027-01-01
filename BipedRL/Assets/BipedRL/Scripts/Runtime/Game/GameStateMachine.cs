using System;

namespace BipedRL.Game
{
    /// <summary>
    /// Runs the current <see cref="IGameState"/> and tells its observers when it changes. It
    /// knows nothing about the game itself: <see cref="GameLoop"/> decides the transitions.
    /// </summary>
    public sealed class GameStateMachine
    {
        public IGameState Current { get; private set; }

        /// <summary>Observer pattern: raised after the new state has been entered.</summary>
        public event Action<IGameState> StateChanged;

        public void ChangeTo(IGameState state)
        {
            Current?.Exit();
            Current = state;
            Current.Enter();
            StateChanged?.Invoke(state);
        }

        public void Tick()
        {
            Current?.Tick();
        }
    }
}
