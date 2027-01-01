using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Keeps the robot in view: the camera moves over the ground with it, without turning, so
    /// the directions of the player's pushes do not change during a run.
    /// </summary>
    public sealed class FollowCamera : MonoBehaviour
    {
        [Tooltip("How fast the camera closes the distance to its place, in 1/s.")]
        [Min(0f)]
        [SerializeField] private float followRate = 4f;

        private GameLoop loop;
        private Vector3 offset;

        public void Connect(GameLoop gameLoop)
        {
            loop = gameLoop;
        }

        private void Awake()
        {
            // The scene places the camera looking at a robot standing at the origin.
            offset = transform.position;
        }

        private void LateUpdate()
        {
            if (loop?.Level == null)
            {
                return;
            }

            // Real time, so it goes back to a new robot during the countdown, when physics is stopped.
            Vector3 place = Vector3.ProjectOnPlane(loop.Level.RobotPosition, Vector3.up) + offset;
            float share = 1f - Mathf.Exp(-followRate * Time.unscaledDeltaTime);
            transform.position = Vector3.Lerp(transform.position, place, share);
        }
    }
}
