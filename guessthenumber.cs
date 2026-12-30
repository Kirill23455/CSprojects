// game setup

Random random = new Random();
int secretNumber = random.Next(1, 21);
int maxGuesses = 5;
int guessCount = 0;
bool hasWon = false;

Console.WriteLine("I'm thinking of a number between 1 and 20.");
Console.WriteLine($"You have {maxGuesses} guesses. Good luck!");

// asking player to guess

while (guessCount < maxGuesses)
{
    guessCount++;
    Console.Write($"\nGuess #{guessCount}: ");
    int guess = Convert.ToInt32(Console.ReadLine());


    // check the guess

    if (guess == secretNumber)
    {
        Console.WriteLine($"Correct! You got it in {guessCount} guesses.");
        hasWon = true;
        break;
    }
    else if (guess < secretNumber)
    {
        Console.WriteLine("Too low.");
    }
    else
    {
        Console.WriteLine("Too high.");
    }
}
// result

if (!hasWon)
{
    Console.WriteLine($"\nOut of guesses! The number was {secretNumber}");
}
