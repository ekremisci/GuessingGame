using System;
using System.Diagnostics;

namespace GuessingGame;

class Program
{
    static void Main(string[] args)
    {
        bool playAgain = true;

        while (playAgain)
        {
            StartNewGame();
            
            Console.Write("\nDo you want to play another round? (yes/no): ");
            string? response = Console.ReadLine()?.ToLower();
            playAgain = (response == "yes" || response == "y");
        }

        Console.WriteLine("Thanks for playing! Goodbye.");
    }

    static void StartNewGame()
    {
        Console.Clear();
        Console.WriteLine("Welcome to the Number Guessing Game!");
        Console.WriteLine("I'm thinking of a number between 1 and 100.");

        int chances = SelectDifficulty();
        int targetNumber = new Random().Next(1, 101);
        int attempts = 0;
        bool isGuessed = false;

        Stopwatch timer = Stopwatch.StartNew();

        Console.WriteLine("\nLet's start the game!");

        while (attempts < chances && !isGuessed)
        {
            Console.Write("\nEnter your guess: ");
            if (!int.TryParse(Console.ReadLine(), out int userGuess))
            {
                Console.WriteLine("Please enter a valid number!");
                continue;
            }

            attempts++;

            if (userGuess == targetNumber)
            {
                timer.Stop();
                isGuessed = true;
                Console.WriteLine($"\nCongratulations! You guessed the correct number in {attempts} attempts.");
                Console.WriteLine($"Time taken: {timer.Elapsed.Seconds} seconds.");
            }
            else if (userGuess < targetNumber)
            {
                Console.WriteLine($"Incorrect! The number is greater than {userGuess}.");
            }
            else
            {
                Console.WriteLine($"Incorrect! The number is less than {userGuess}.");
            }

            if (!isGuessed && attempts < chances)
            {
                Console.WriteLine($"Remaining chances: {chances - attempts}");
            }
        }

        if (!isGuessed)
        {
            timer.Stop();
            Console.WriteLine($"\nGame Over! You ran out of chances. The number was: {targetNumber}");
        }
    }

    static int SelectDifficulty()
    {
        Console.WriteLine("\nPlease select the difficulty level:");
        Console.WriteLine("1. Easy (10 chances)");
        Console.WriteLine("2. Medium (5 chances)");
        Console.WriteLine("3. Hard (3 chances)");

        while (true)
        {
            Console.Write("\nEnter your choice: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nGreat! You have selected the Easy difficulty level.");
                    return 10;
                case "2":
                    Console.WriteLine("\nGreat! You have selected the Medium difficulty level.");
                    return 5;
                case "3":
                    Console.WriteLine("\nGreat! You have selected the Hard difficulty level.");
                    return 3;
                default:
                    Console.WriteLine("Invalid choice. Please select 1, 2, or 3.");
                    break;
            }
        }
    }
}