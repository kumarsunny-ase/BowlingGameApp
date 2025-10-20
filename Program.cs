using BowlingGameApp.Game;

namespace BowlingGameApp;
class Program
{
    static void Main()
    {
        var game = new BowlingGame();
        Console.WriteLine("Welcome to the Bowling Game!");
        Console.WriteLine("Enter number of pins knocked down per throw (0-10).");

        int frame = 1;
        int roll = 1;
        int pinsLeft = 10;

        while (frame <= 10)
        {
            Console.Write($"Frame {frame}, Roll {roll} - Pins left ({pinsLeft}): ");
            if (!int.TryParse(Console.ReadLine(), out int pins) || pins < 0 || pins > pinsLeft)
            {
                Console.WriteLine("Invalid input. Please enter a number between 0 and " + pinsLeft);
                continue;
            }

            game.Roll(pins);

            if (frame < 10)
            {
                if (roll == 1 && pins == 10)
                {
                    Console.WriteLine("Strike!");
                    frame++;
                    roll = 1;
                    pinsLeft = 10;
                }
                else if (roll == 1)
                {
                    pinsLeft -= pins;
                    roll = 2;
                }
                else
                {
                    if (pinsLeft - pins == 0)
                        Console.WriteLine("Spare!");
                    frame++;
                    roll = 1;
                    pinsLeft = 10;
                }
            }
            else // 10th frame
            {
                if (roll == 1 && pins == 10)
                {
                    Console.WriteLine("Strike!");
                    roll++;
                    pinsLeft = 10;
                }
                else if (roll == 1)
                {
                    pinsLeft -= pins;
                    roll = 2;
                }
                else if (roll == 2)
                {
                    if (pinsLeft - pins == 0)
                    {
                        Console.WriteLine("pare! You get one more roll.");
                        roll = 3;
                        pinsLeft = 10;
                    }
                    else if (pinsLeft == 0)
                    {
                        roll = 3;
                        pinsLeft = 10;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            Console.WriteLine($"Current Total Score: {game.GetScore()}");
        }

        Console.WriteLine($"Game Over! Final Score: {game.GetScore()}");
    }
}

