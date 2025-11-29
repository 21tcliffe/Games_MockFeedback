using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Number_Guessing_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Do you want to play: ");
            Console.WriteLine("A guessing game (enter 1)");
            Console.WriteLine("Rock paper scissors (enter 2)");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                GuessingGame();
            }
            else if (choice == "2")
            {
                RockPaperScissors();
            }
        }

        static void GuessingGame()
        {
            Random random = new Random();
            int toGuess = random.Next(0, 100);
            int numGuesses = 1;
            while (true)
            {
                Console.WriteLine(" ");
                Console.WriteLine("Guess a number between 1 and 100.");
                int userInput = Convert.ToInt32(Console.ReadLine());
                int difference = Math.Abs(toGuess - userInput);
                if (difference == 0)
                {
                    Console.WriteLine($"Well done you guessed the number in {numGuesses} guesses");
                    return;
                }
                else if (difference <= 3)
                {
                    Console.WriteLine("You are very close. <=3");
                }
                else if (difference <= 5) 
                {
                    Console.WriteLine("You are quite close. <=5");
                }
                else if (difference <= 10)
                {
                    Console.WriteLine("You are somewhat close <=10");
                }
                else if (difference <= 25)
                {
                    Console.WriteLine("You are not very close <=25");
                }
                else
                {
                    Console.WriteLine("You are very far away. >25");
                }
                numGuesses++;
            }
        }

        static void RockPaperScissors()
        {
            Console.WriteLine("Best of 3.");
            Random random = new Random();
            int playerWins = 0;
            for (int i = 0; i < 3; i++) 
            {
                int computerNum = random.Next(1, 4);
                Console.WriteLine(" ");
                Console.WriteLine($"Round number {i + 1}.");
                Console.WriteLine("'Rock', 'Paper', or 'Scissors'");
                string userString = Console.ReadLine();
                if (userString == "Rock" || userString == "rock")
                {
                    if (computerNum == 1)
                    {
                        Console.WriteLine("Computer played rock.");
                        Console.WriteLine("Draw. Play one more game.");
                        i--;
                    }
                    else if (computerNum == 2)
                    {
                        Console.WriteLine("Computer played paper.");
                        Console.WriteLine("You lose.");
                    }
                    else if (computerNum == 3)
                    {
                        Console.WriteLine("Computer played scissors.");
                        Console.WriteLine("You win.");
                        playerWins++;
                    }
                }
                else if (userString == "Paper" || userString == "paper")
                {
                    if (computerNum == 2)
                    {
                        Console.WriteLine("Computer played paper.");
                        Console.WriteLine("Draw. Play one more game.");
                        i--;
                    }
                    else if (computerNum == 3)
                    {
                        Console.WriteLine("Computer played scissors.");
                        Console.WriteLine("You lose.");
                    }
                    else if (computerNum == 1)
                    {
                        Console.WriteLine("Computer played rock.");
                        Console.WriteLine("You win.");
                        playerWins++;
                    }
                }
                else if (userString == "Scissors" || userString == "scissors")
                {
                    if (computerNum == 3)
                    {
                        Console.WriteLine("Computer played scissors.");
                        Console.WriteLine("Draw. Play one more game.");
                        i--;
                    }
                    else if (computerNum == 1)
                    {
                        Console.WriteLine("Computer played rock.");
                        Console.WriteLine("You lose.");
                    }
                    else if (computerNum == 2)
                    {
                        Console.WriteLine("Computer played paper.");
                        Console.WriteLine("You win.");
                        playerWins++;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Try again.");
                    i--;
                }

            }
            if (playerWins >= 2)
            {
                Console.WriteLine(" ");
                Console.WriteLine("You win!");
                Console.WriteLine(" ");
            }
            else
            {
                Console.WriteLine(" ");
                Console.WriteLine("You lose!");
                Console.WriteLine(" ");
            }
        }
    }
}
