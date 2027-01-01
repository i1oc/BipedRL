using BipedRL.Game;
using BipedRL.Pushes;
using UnityEngine;

namespace BipedRL.UI
{
    /// <summary>
    /// Shows each push for a moment as an arrow from the robot's pelvis: it points where the
    /// push goes, it is longer the harder the push, and its colour tells who pushed.
    /// </summary>
    public sealed class PushArrow : MonoBehaviour
    {
        // Where the arrow's head starts, as a fraction of its length. The head needs two points
        // almost in the same place for the line to become wider at once.
        private const float HeadStart = 0.7f;
        private const float HeadGap = 0.001f;

        [SerializeField] private Material opponentMaterial;
        [SerializeField] private Material playerMaterial;

        [Tooltip("Time the arrow is shown, in seconds.")]
        [Min(0f)]
        [SerializeField] private float duration = 0.8f;

        [Tooltip("Length of the arrow for a push of 1 m/s, in metres.")]
        [Min(0f)]
        [SerializeField] private float lengthPerSpeed = 2f;

        private LineRenderer line;
        private float hideTime;

        /// <summary>Shows the pushes of a level. Called once for each level.</summary>
        public void Watch(ILevel level)
        {
            level.RunStarted += Hide;
            level.OpponentPushed += ShowOpponentPush;
            level.PlayerPushed += ShowPlayerPush;
        }

        private void Awake()
        {
            line = gameObject.AddComponent<LineRenderer>();
            line.positionCount = 4;
            line.widthCurve = new AnimationCurve(
                new Keyframe(0f, 0.06f), new Keyframe(HeadStart, 0.06f),
                new Keyframe(HeadStart + HeadGap, 0.25f), new Keyframe(1f, 0f));
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Hide();
        }

        private void Update()
        {
            if (Time.time >= hideTime)
            {
                Hide();
            }
        }

        private void ShowOpponentPush(PushCommand push)
        {
            Show(push, opponentMaterial);
        }

        private void ShowPlayerPush(PushCommand push)
        {
            Show(push, playerMaterial);
        }

        private void Show(PushCommand push, Material material)
        {
            Vector3 arrow = push.Velocity * lengthPerSpeed;
            line.sharedMaterial = material;
            line.SetPosition(0, push.Origin);
            line.SetPosition(1, push.Origin + arrow * HeadStart);
            line.SetPosition(2, push.Origin + arrow * (HeadStart + HeadGap));
            line.SetPosition(3, push.Origin + arrow);
            line.enabled = true;
            hideTime = Time.time + duration;
        }

        private void Hide()
        {
            line.enabled = false;
        }
    }
}
