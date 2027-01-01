using BipedRL.UI;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Creates the game loop and gives each object of the scene what it needs. It replaces
    /// singletons: every dependency is passed here, in plain sight.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private StandLevel level;
        [SerializeField] private Hud hud;

        [Tooltip("Seconds between choosing to play and the start of the run.")]
        [Min(0f)]
        [SerializeField] private float countdown = 3f;

        private GameLoop loop;

        /// <summary>Used by editor tools that create level scenes.</summary>
        public void Configure(StandLevel standLevel, Hud levelHud)
        {
            level = standLevel;
            hud = levelHud;
        }

        // In Start, once every object of the scene is awake and the HUD document is loaded.
        private void Start()
        {
            loop = new GameLoop(level, countdown);
            hud.Connect(loop, level);
            loop.Start();
        }

        private void Update()
        {
            loop.StateMachine.Tick();
        }
    }
}
