using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading.Channels;

namespace HangmanGame
{
    internal class Hangman
    {
        private static Random random = new Random();

        public HashSet<char> guessedLetters = new HashSet<char>();
        public Status Status { get; set; } = Status.NoStarted;
        public string SecretWord { get; private set; }

        private bool[] openIndexes;

        private const int MaxAttempts = 6;
        public int ErrorsCounter { get; set; }

        public string PickSecretWord()
        {
            string words = @"C:\Users\Yura\Desktop\WordsStock.txt";
            string[] wordList = File.ReadAllLines(words);

            if(wordList.Length == 0)
            {
                throw new InvalidOperationException("The word list is empty.");
            }

            SecretWord = wordList[random.Next(wordList.Length)].ToLower();

            openIndexes = new bool[SecretWord.Length];

            Status = Status.InProgres;

            return SecretWord;
        }

        public string MakeGuess(char letter)
        {

            if (string.IsNullOrEmpty(SecretWord))
            {
                throw new InvalidOperationException("Secret word is not set. Call PickSecretWord() first.");
            }

            letter = char.ToLower(letter);

            if (!guessedLetters.Add(letter))
            {
                throw new ArgumentException("You have already chosen this letter.");
            }
            
            bool openAny = false;

            StringBuilder sb = new StringBuilder();

            for(int i = 0; i < SecretWord.Length; i++)
            {
                if(letter == SecretWord[i])
                {
                    openIndexes[i] = true;
                    openAny = true;
                }

                sb.Append(openIndexes[i] ? SecretWord[i] : '_');
            }

            if(!openAny)
            {
                ErrorsCounter++;
            }

            return sb.ToString();
        }

        public bool Lost()
        {
            if(ErrorsCounter >= MaxAttempts)
            {
                Status = Status.Lost;
                return true;
            }
            return false;
        }

        public bool Won()
        {
            if(openIndexes == null)
            {
                return false; 
            }


            foreach(var open in openIndexes)
            {
                if (!open)
                {
                    return false;
                }
            }

            Status = Status.Won;
            return true;
        }

        public void Guessed()
        {
            Console.Write("Letters that have already been used: ");
            Console.WriteLine(string.Join(", ", guessedLetters));
        }

    }
}
