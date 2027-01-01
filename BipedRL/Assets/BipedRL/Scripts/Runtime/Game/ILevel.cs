using System;

namespace BipedRL.Game
{
    /// <summary>
    /// What the game loop needs from a level. The states depend on this interface and not on a
    /// concrete level, so every level uses the same loop.
    /// </summary>
    public interface ILevel
    {
        event Action LevelWon;
        event Action LevelFailed;

        /// <summary>Creates the robot and everything else a run needs.</summary>
        void StartRun();

        /// <summary>Advances the run clock. Called only while the game is running.</summary>
        void Tick();

        /// <summary>Destroys what the run created. Does nothing when there is no run.</summary>
        void EndRun();
    }
}
