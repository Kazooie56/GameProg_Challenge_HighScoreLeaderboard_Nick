using Challenge_HighScoreLeaderboard_Nick;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace Challenge_HighScoreLeaderboard_Nick
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int number = random.Next(1, 1001);
            string path = "High Scores.txt";
            string updatedScores;
            string newHighScore = "";

            DisplayScore();



            void DisplayScore()
            {
                Console.WriteLine($"Score: {number}!");
                Thread.Sleep(1000);

                Console.WriteLine($"\nWrite your initials");
                string initials = Console.ReadLine();

                if (initials.Length != 3)
                {
                    Console.WriteLine("It cannot be more or less than 3 digits.");
                    Thread.Sleep(1000);
                    Console.Clear();
                    DisplayScore();
                    return;
                }


                newHighScore = $"{number} {initials}";

                Console.CursorVisible = false;
                Thread.Sleep(1000);
                Console.SetCursorPosition(0, 3);
                Console.Write("                                                  ");
                Thread.Sleep(1000);
                Console.SetCursorPosition(0, 2);
                Console.Write("                                                  ");
                Thread.Sleep(1000);
                Console.SetCursorPosition(0, 0);
                Console.Write("            ");
                Thread.Sleep(1000);


                DisplayHighScoreScreen();
            }

            void DisplayHighScoreScreen()
            {
                if (File.Exists(path))
                {
                    string oldScores = File.ReadAllText(path);
                    updatedScores = oldScores + "," + newHighScore;     // this makes it write the code perfectly
                }
                else
                {
                    updatedScores = newHighScore;
                }

                string[] scoreArray = updatedScores.Split(',');         // .Split will split this string whenever it sees a ",".  So "100 ABC, 200 DEF" becomes "100 ABC" "200 DEF". 

                int[] numbers = new int[scoreArray.Length];             // We're grabbing the length of the score array, which is our new set of scores from the text above
                for (int i = 0; i < scoreArray.Length; i++)             // for every i, this part is familiar
                {
                    string[] parts = scoreArray[i].Split(' ');          // .Split again, except the difference is the spaces. separating "100 ABC" to "100" "ABC"
                    numbers[i] = int.Parse(parts[0]);                   // This part is confusing, but here’s what happens:
                                                                        // Each score in scoreArrayis made up of at least three numbers and 3 letters "100 ABC".
                                                                        // We split that string by the space, so parts[0] = "100" (the number) and parts[1] = "ABC" (the initials).
                                                                        // Then we convert parts[0] from a string to an integer using int.Parse().
                                                                        // We store that integer in numbers[i], where i is the index of the current score.
                                                                        // This loop repeats for every score, so even though it looks like we'd be grabbing from parts[0] every time and it would never update,
                                                                        // numbers[] ends up containing all the numeric scores in the same order as scoreArray[].
                }

                Array.Sort(numbers, scoreArray);                        // sorts our numbers first
                Array.Reverse(scoreArray);                              // Reverse to get highest first

                updatedScores = string.Join(",", scoreArray);           // Combine back to string for writing
                File.WriteAllText(path, updatedScores);

                Console.WriteLine("HIGH SCORES:");                      // Display sorted scores
                Console.WriteLine("");                                  // Just for the space between the high scores and the scores themselves

                foreach (string s in scoreArray)
                {
                    Console.WriteLine("               " + s);
                    Thread.Sleep(500);
                }

                Console.WriteLine("Press any key to end the game...");
                Console.ReadKey();
            }
        }
    }
}

//Displays a high score screen
//The highscore information should be read from / written to a text file
//The first time you run the game, there will only be 1 score. Each time you run the program, there will be 1 more score added
//Display the scores from highest to lowest

//Submit:

//github repo link
