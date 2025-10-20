using System;
namespace BowlingGameApp.Game
{
    public class BowlingGame
    {
        private readonly List<int> _rolls = new List<int>();

        public void Roll(int pins)
        {
            _rolls.Add(pins);
        }


        /// <summary>
        /// Calculates and returns the total score for the current game.
        /// </summary>
        /// /// <returns>The total score.</returns>
        public int GetScore()
        {
            int score = 0;
            int rollIndex = 0;

            for (int frame = 0; frame < 10 && rollIndex < _rolls.Count; frame++)
            {
                if (IsStrike(rollIndex))
                {
                    score += 10 + StrikeBonus(rollIndex);
                    rollIndex++;
                }
                else if (IsSpare(rollIndex))
                {
                    score += 10 + SpareBonus(rollIndex);
                    rollIndex += 2;
                }
                else
                {
                    score += FrameScore(rollIndex);
                    rollIndex += 2;
                }
            }

            return score;
        }


        private bool IsStrike(int rollIndex)
        {
            return rollIndex < _rolls.Count && _rolls[rollIndex] == 10;
        }


        private bool IsSpare(int rollIndex)
        {
            return rollIndex + 1 < _rolls.Count &&
                   _rolls[rollIndex] + _rolls[rollIndex + 1] == 10;
        }


        private int StrikeBonus(int rollIndex)
        {
            int bonus = 0;

            if (rollIndex + 1 < _rolls.Count)
            {
                bonus += _rolls[rollIndex + 1];
            }

            if (rollIndex + 2 < _rolls.Count)
            {
                bonus += _rolls[rollIndex + 2];
            }

            return bonus;
        }


        private int SpareBonus(int rollIndex)
        {
            if (rollIndex + 2 < _rolls.Count)
            {
                return _rolls[rollIndex + 2];
            }

            return 0;
        }


        private int FrameScore(int rollIndex)
        {
            int score = 0;

            if (rollIndex < _rolls.Count)
            {
                score += _rolls[rollIndex];
            }

            if (rollIndex + 1 < _rolls.Count)
            {
                score += _rolls[rollIndex + 1];
            }

            return score;
        }
    }
}

