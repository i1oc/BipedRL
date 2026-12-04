using System.Collections.Generic;
using UnityEngine;

namespace BipedRL.Robot
{
    /// <summary>
    /// Decorator pattern: the readings of another <see cref="ISensorReadings"/> with uniform
    /// noise added, as in Unitree's training. Each read draws new noise, like a real sensor.
    /// Only what the policy observes goes through it; the rewards keep the exact state.
    /// </summary>
    public sealed class NoisySensorReadings : ISensorReadings
    {
        private readonly ISensorReadings readings;
        private readonly SensorNoise noise;

        // Reused on every read so nothing is allocated during training.
        private readonly List<float> jointPositions = new List<float>();
        private readonly List<float> jointVelocities = new List<float>();

        public NoisySensorReadings(ISensorReadings readings, SensorNoise noise)
        {
            this.readings = readings;
            this.noise = noise;
        }

        public Vector3 BaseAngularVelocity => readings.BaseAngularVelocity + Noise(noise.AngularVelocity);

        public Vector3 ProjectedGravity => readings.ProjectedGravity + Noise(noise.Gravity);

        public IReadOnlyList<float> JointPositions => AddNoise(readings.JointPositions, noise.JointPosition, jointPositions);

        public IReadOnlyList<float> JointVelocities => AddNoise(readings.JointVelocities, noise.JointVelocity, jointVelocities);

        private static IReadOnlyList<float> AddNoise(IReadOnlyList<float> values, float amplitude, List<float> result)
        {
            result.Clear();
            for (int i = 0; i < values.Count; i++)
            {
                result.Add(values[i] + Random.Range(-amplitude, amplitude));
            }

            return result;
        }

        private static Vector3 Noise(float amplitude)
        {
            return new Vector3(Random.Range(-amplitude, amplitude),
                               Random.Range(-amplitude, amplitude),
                               Random.Range(-amplitude, amplitude));
        }
    }
}
