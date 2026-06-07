Random random = new();

int secretNumber = random.Next(1, 101);

Console.WriteLine("== Welcome to the Guessing Game! ==");
Console.WriteLine("");
Console.WriteLine("Please enter your guess.");

while (true)
{

    string guess = Console.ReadLine() ?? "";
    if (!int.TryParse(guess, out int guessedNumber))
    {
        Console.WriteLine("That's not a valid number! Please use digits only.\n");
        continue;
    }

    Console.WriteLine($"You guessed {guess}.");

    if (guessedNumber > secretNumber)
    {
        Console.WriteLine("");
        Console.WriteLine("Too high!");
        Console.WriteLine("");
    }
    else if (guessedNumber < secretNumber)
    {
        Console.WriteLine("");
        Console.WriteLine("Too low!");
        Console.WriteLine("");
    }
    else if (guessedNumber == secretNumber)
    {
        Console.WriteLine("");
        Console.WriteLine("You guessed the number!");
        Console.WriteLine(" == You win! ==");
        return;
    }
    else
    {
        Console.WriteLine("Invalid number.");
        Console.WriteLine("");
    }
    Console.WriteLine("Try again!");
    Console.WriteLine("-----------------");
    Console.WriteLine("Enter your guess:");
}
