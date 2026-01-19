using MathGame;

GameLogic gameLogic = new MathGame.GameLogic();

Random random = new Random();

bool shouldExit = false;

while (!shouldExit)
{
    Console.WriteLine("Welcome to the C# Academy Math Game!");
    Console.WriteLine("Choose an option:");
    Console.WriteLine("0. Random Operation");
    Console.WriteLine("1. Addition");
    Console.WriteLine("2. Subtraction");
    Console.WriteLine("3. Multiplication");
    Console.WriteLine("4. Division");
    Console.WriteLine("5. View Game History");
    Console.WriteLine("6. Exit");

    int answer;

    while (!int.TryParse(Console.ReadLine(), out answer) || answer < 0 || answer > 6)
    {
        Console.WriteLine("Invalid input. Please enter a number between 0 and 6.");
    }

    switch (answer)
    {
        case 0:
            gameLogic.RunGame('.');
            break;
        case 1:
            gameLogic.RunGame('+');
            break;
        case 2:
            gameLogic.RunGame('-');
            break;
        case 3:
            gameLogic.RunGame('*');
            break;
        case 4:
            gameLogic.RunGame('/');
            break;
        case 5:
            gameLogic.ViewGameHistory();
            break;
        case 6:
            shouldExit = true;
            break;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}
