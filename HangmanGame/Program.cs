using System;



namespace HangmanGame
{
    public class Program
    {
        static void Main(string[] args)
        {
            Hangman hangman = new Hangman();
            hangman.PickSecretWord();

            Console.WriteLine($"The word consist {hangman.SecretWord.Length} letters.");
            Console.WriteLine("Try to guess the word");
            Console.WriteLine();


            while(!hangman.Won() && !hangman.Lost())
            {
                Console.WriteLine("Pick a letter");
                char letter = Console.ReadLine().ToCharArray()[0];
                string state = hangman.MakeGuess(letter);
                Console.WriteLine(state);

                hangman.Guessed();
                Console.WriteLine();
                Console.WriteLine($"Errors: {hangman.ErrorsCounter}/6");
                
            }

            if (hangman.Lost())
            {
                Console.WriteLine("You`re hanged.");
                Console.WriteLine($"The word was: {hangman.SecretWord}");
            }
            else
            {
                Console.WriteLine("You Won!");
            }

        }
    }
}
