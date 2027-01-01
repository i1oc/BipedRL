namespace BipedRL.Game
{
    /// <summary>
    /// State pattern: one state of the game loop. The <see cref="GameStateMachine"/> runs one
    /// state at a time, so no code needs flags to know what the game is doing.
    /// </summary>
    public interface IGameState
    {
        /// <summary>Called once when the state becomes the current one.</summary>
        void Enter();

        /// <summary>Called every frame while the state is the current one.</summary>
        void Tick();

        /// <summary>Called once before another state takes over.</summary>
        void Exit();
    }
}
