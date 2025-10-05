using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace Hangman
{
    class Game
    {
        public string secret = " ";  // Secret word
        public bool gameover = false;
        public int RemainingMoves = 6; // Number of allowed wrong guesses
        public List<char> wrongGuesses = new List<char>(); // Track wrong guesses
        public char[] guessLetters; // Array to hold guessed letters
        private List<string> WordDictionary; // List to hold possible words
        public char playerGuess;

        public string GenerateRandomWord()
        {
            Random random = new Random();
            int index = random.Next(WordDictionary.Count);
            return WordDictionary[index];
        }

        private void LoadWordDictionary()
        {
            WordDictionary = new List<string>();
            try
            {
                WordDictionary = new List<string>(File.ReadAllLines("words.txt"));
            }
            catch (Exception)
            {
                Console.WriteLine("Error loading dictionary file.");
            }
        }

        // Method to check and update letters in the word
        public void CheckLetterAgainstWord(char playerGuess)
        {
            bool found = false;

            // Loop through the word and check each letter
            for (int i = 0; i < secret.Length; i++)
            {
                if (secret[i] == Char.ToUpper(playerGuess))  // Compare guess to the word (case-insensitive)
                {
                    if(guessLetters.Contains(playerGuess))
                    {
                        Console.WriteLine("Letter already guessed! Guess again.");
                    }
                    guessLetters[i] = secret[i];  // Update the guessed letter in the array
                    found = true;
                }
            }

            // If the guess is incorrect, decrease remaining moves and add to wrong guesses list
            if (found==false)
            {
                {  
               
                    if (wrongGuesses.Contains(Char.ToUpper(playerGuess)))
                    {
                        Console.WriteLine("Incorrect letter already guessed. Guess again!");
                    }
                    else
                    {
                       RemainingMoves--;
                      wrongGuesses.Add(Char.ToUpper(playerGuess));
                    }
                }
            }
        
       }

        public bool CheckIfWon()
        {
            return !new string(guessLetters).Contains('_');  // Check if there are any remaining underscores
        }

        public Game()
        {
            LoadWordDictionary();
            secret = GenerateRandomWord();
            secret= "SWEET";
            guessLetters = new char[secret.Length];

            // Initialize the guessLetters array with underscores
            for (int i = 0; i < guessLetters.Length; i++)
            {
                guessLetters[i] = '_';
            }
            Console.WriteLine("The word has been selected.");
        }

        public string DrawBody()
        {
            string body = "Hangman: ";
            switch (RemainingMoves)
            {
    
                case 5:
                    body += "\n O";
                    break;

                case 4:
                    body += "\n  O \n -";
                    break;
                case 3:
                    body +="\n  O \n -|";
                    break;
                case 2:
                    body += "\n  O \n -|- ";
                    break;
                case 1:
                    body += "\n  O \n -|- \n | ";
                    break;
                case 0: 
                    body+= "\n  O \n -|- \n | |";
                    break;
                default:
                    body += " " ;
                    
                    break;
            }
            return body;
        }

        // Display the game status (word progress, remaining moves, wrong guesses, hangman body)
        public void DisplayGameStatus()
        {
            string wordSoFar = new string(guessLetters);  // Convert guessLetters to a string for display

            Console.WriteLine($"Word: {wordSoFar}");
            Console.WriteLine($"Remaining Moves: {RemainingMoves}");
            Console.WriteLine($"Wrong guesses: {string.Join(", ", wrongGuesses)}");
            Console.WriteLine(DrawBody());
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            Console.WriteLine("Welcome to Hangman!");

            while (!game.gameover && game.RemainingMoves > 0)
            {
                game.DisplayGameStatus();

                Console.Write("Enter a guess: ");
                char playerGuess = Console.ReadKey().KeyChar;
                Console.WriteLine();// separates text in terminal 
                game.CheckLetterAgainstWord(playerGuess);
                if (game.CheckIfWon())
                {
                    Console.WriteLine(); // separates text in terminal 
                    Console.WriteLine("\n Congratulations! You won!");
                    game.gameover = true;
                }
            }
            if (game.RemainingMoves == 0)
            {
                game.DisplayGameStatus();
                Console.WriteLine(" Game Over! The word was: " + game.secret);
            }
        }
    }
}