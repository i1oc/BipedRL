using BipedRL.Commands;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BipedRL.Game
{
    /// <summary>
    /// Turns the player's keys into commands. It decides nothing about the game: the loop
    /// ignores the requests that make no sense in the current state.
    /// </summary>
    public sealed class PlayerInputHandler : MonoBehaviour
    {
        private const string ActionMap = "Level";

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private PlayerPushSettings pushSettings;

        [Tooltip("Camera the player looks through: pushing up pushes the robot away from it.")]
        [SerializeField] private Transform view;

        private GameLoop loop;
        private LevelController level;
        private ICommand restart;
        private ICommand pause;
        private InputActionMap actions;
        private float nextPushTime;

        public void Connect(GameLoop gameLoop, LevelController playedLevel)
        {
            loop = gameLoop;
            level = playedLevel;
            restart = new RestartCommand(gameLoop);
            pause = new PauseCommand(gameLoop);

            actions = controls.FindActionMap(ActionMap, true);
            actions.FindAction("Push", true).performed += OnPush;
            actions.FindAction("Restart", true).performed += OnRestart;
            actions.FindAction("Pause", true).performed += OnPause;
            actions.Enable();
        }

        // The actions belong to an asset that outlives the scene, so they must be released.
        private void OnDestroy()
        {
            if (actions == null)
            {
                return;
            }

            actions.FindAction("Push", true).performed -= OnPush;
            actions.FindAction("Restart", true).performed -= OnRestart;
            actions.FindAction("Pause", true).performed -= OnPause;
            actions.Disable();
        }

        private void OnPush(InputAction.CallbackContext context)
        {
            if (!loop.IsRunning || Time.time < nextPushTime)
            {
                return;
            }

            Vector2 input = context.ReadValue<Vector2>();
            Vector3 direction = Vector3.ProjectOnPlane(view.right * input.x + view.forward * input.y, Vector3.up).normalized;
            level.PushRobot(direction * pushSettings.Speed);
            nextPushTime = Time.time + pushSettings.Cooldown;
        }

        private void OnRestart(InputAction.CallbackContext context)
        {
            restart.Execute();
        }

        private void OnPause(InputAction.CallbackContext context)
        {
            pause.Execute();
        }
    }
}
