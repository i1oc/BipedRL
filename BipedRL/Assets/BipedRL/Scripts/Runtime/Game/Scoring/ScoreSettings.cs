using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Points of each achievement, shared by every level.
    /// </summary>
    [CreateAssetMenu(fileName = "ScoreSettings", menuName = "BipedRL/Score Settings")]
    public sealed class ScoreSettings : ScriptableObject
    {
        [Tooltip("Points for each second the robot stays up.")]
        [Min(0)]
        [SerializeField] private int pointsPerSecond = 10;

        [Tooltip("Points for resisting a push of 1 m/s; a harder push gives more.")]
        [Min(0)]
        [SerializeField] private int pointsPerPushSpeed = 200;

        [Tooltip("Points for winning the level.")]
        [Min(0)]
        [SerializeField] private int winBonus = 500;

        [Tooltip("Points for each target the robot walks to.")]
        [Min(0)]
        [SerializeField] private int pointsPerGoal = 200;

        [Tooltip("Points for each second left after reaching every target.")]
        [Min(0)]
        [SerializeField] private int pointsPerSecondLeft = 10;

        public int PointsPerSecond => pointsPerSecond;
        public int PointsPerPushSpeed => pointsPerPushSpeed;
        public int WinBonus => winBonus;
        public int PointsPerGoal => pointsPerGoal;
        public int PointsPerSecondLeft => pointsPerSecondLeft;
    }
}
