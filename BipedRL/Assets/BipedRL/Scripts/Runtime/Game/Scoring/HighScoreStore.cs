using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Saves the best score of each level between sessions, in Unity's player preferences.
    /// </summary>
    public sealed class HighScoreStore
    {
        private const string KeyPrefix = "BestScore.";

        /// <summary>Best score of a level, or 0 if it has not been played.</summary>
        public int Best(string levelName)
        {
            return PlayerPrefs.GetInt(KeyPrefix + levelName, 0);
        }

        /// <summary>Saves the score if it beats the best one of the level.</summary>
        public void Submit(string levelName, int score)
        {
            if (score <= Best(levelName))
            {
                return;
            }

            PlayerPrefs.SetInt(KeyPrefix + levelName, score);
            PlayerPrefs.Save();
        }
    }
}
