using System;
using System.Diagnostics;

namespace MathGame
{
    public class GameLogic
    {
        public List<string> GameHistory { get; set; } = new List<string>();
        Random random = new Random();

        public int[] GenerateNumbers(char operation)
        {
            if (operation == '/')
            {
                int a = random.Next(1, 101);
                int b = random.Next(1, 101);
                while (a % b != 0)
                {
                    a = random.Next(1, 101);
                    b = random.Next(1, 101);
                }
                return new int[] { a, b };
            }
            else
            {
                int a = random.Next(1, 101);
                int b = random.Next(1, 101);
                return new int[] { a, b };
            }
        }

        public int GetRounds()
        {
            Console.WriteLine("Enter the number of rounds you want to play:");
            int rounds;
            while (!int.TryParse(Console.ReadLine(), out rounds) || rounds <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive integer.");
            }
            return rounds;
        }

        public char GetRandomOperation()
        {
            char[] operations = new char[] { '+', '-', '*', '/' };
            return operations[random.Next(operations.Length)];
        }

        public int GetUserAnswer()
        {
            int userAnswer;
            while (!int.TryParse(Console.ReadLine(), out userAnswer))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
            return userAnswer;
        }

        public void RunGame(char operation)
        {
            char op;

            int rounds = GetRounds();
            int correctAnswers = 0;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            for (int i = 0; i < rounds; i++)
            {
                if (operation == '.')
                {
                    op = GetRandomOperation();
                }
                else
                {
                    op = operation;
                }
                int[] numbers = GenerateNumbers(op);
                int a = numbers[0];
                int b = numbers[1];

                Console.WriteLine($"What is {a} {op} {b}?");

                int userAnswer = GetUserAnswer();

                int correctAnswer = MathOperation(op, a, b);
                if (userAnswer == correctAnswer)
                {
                    correctAnswers++;
                    Console.WriteLine("Correct!");
                    GameHistory.Add($"{a} {op} {b} = {correctAnswer} (User answered: {userAnswer}) - Correct");
                }
                else
                {
                    Console.WriteLine($"Incorrect. The correct answer is {correctAnswer}.");
                    GameHistory.Add($"{a} {op} {b} = {correctAnswer} (User answered: {userAnswer}) - Incorrect");
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"You completed {rounds} rounds with {correctAnswers} correct answers in {stopwatch.Elapsed.TotalSeconds:F2} seconds.");
        }

        public int MathOperation(char operation, int a, int b)
        {
            switch (operation)
            {
                case '+':
                    return a + b;
                case '-':
                    return a - b;
                case '*':
                    return a * b;
                case '/':
                    if (b == 0)
                    {
                        throw new DivideByZeroException("Cannot divide by zero.");
                    }
                    return a / b;
                default:
                    throw new InvalidOperationException("Invalid operation.");
            }
        }

        public void ViewGameHistory()
        {
            if (GameHistory.Count == 0)
            {
                Console.WriteLine("No game history available.");
                return;
            }

            Console.WriteLine("Game History:");
            foreach (string record in GameHistory)
            {
                Console.WriteLine(record);
            }
        }
    }
}