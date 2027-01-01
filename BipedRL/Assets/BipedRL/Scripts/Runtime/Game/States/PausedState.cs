using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>The run is frozen: with a zero time scale, physics and the policy stop.</summary>
    public sealed class PausedState : IGameState
    {
        private float previousTimeScale;

        public void Enter()
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }

        public void Tick()
        {
        }

        public void Exit()
        {
            Time.timeScale = previousTimeScale;
        }
    }
}
