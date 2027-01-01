using BipedRL.Robot;

namespace BipedRL.Agents
{
    /// <summary>
    /// Strategy pattern: a way to fail, such as falling. It only reads the robot, so the
    /// training episodes and the fall detector of the game share the same conditions. The
    /// episode ends as soon as any
    /// condition is met.
    /// </summary>
    public interface ITerminationCondition
    {
        bool IsMet(RobotState state);
    }
}
