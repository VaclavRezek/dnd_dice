using System;
namespace DndDice;
public class Dice 
{
    static void Main() 
    {
        // Console.WriteLine("Hello World!");

        Random rnd = new Random();
        int value = 0;
        bool seeDice = false;
        bool run = true;

        Console.WriteLine();
        Console.Write("Welcome to the Dice Rolling program! Please, select how many dice you want to roll: ");
        string? input = Console.ReadLine();
        int diceNumberInt = 0;
        int diceSidesInt = 0;
        bool success = int.TryParse(input, out diceNumberInt);

        if (!success || diceNumberInt <= 0)
        {
            Console.WriteLine(input + " is not a valid input. Please start the program again.");
            run = false;
            Console.ReadLine();
            return;
        }
        
        Console.Write("Now please select, how many sides does your die have: ");
        input = Console.ReadLine();
        success = int.TryParse(input, out diceSidesInt);

        if ((!success && run) || diceSidesInt <= 0) 
        {
            Console.WriteLine(input + " is not a valid input. Please start the program again.");
            run = false;
            Console.ReadLine();
            return;
        }

        Console.Write("If there is a modifier you want to add, please write it here (if not, hit Enter): ");
        input = Console.ReadLine();
        int modifier;
        success = int.TryParse(input, out modifier);

        Console.Write("Do you want to see separate rolls? (y / n): ");
        string? seeDiceStr = Console.ReadLine();

        if (seeDiceStr == "y")
        {
            seeDice = true;
        }

        if (success && modifier > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Rolling " + diceNumberInt + "d" + diceSidesInt + " + " + modifier);
            Console.WriteLine("---------------");
        }

        if (success && modifier < 0)
        {
            Console.WriteLine();
            Console.WriteLine("Rolling " + diceNumberInt + "d" + diceSidesInt + " " + modifier);
            Console.WriteLine("---------------");
        }        

        if (!success)
        {
            Console.WriteLine();
            Console.WriteLine("Rolling " + diceNumberInt + "d" + diceSidesInt);
            Console.WriteLine("---------------");
        }

        if (success && modifier == 0)
        {
            Console.WriteLine();
            Console.WriteLine("Rolling " + diceNumberInt + "d" + diceSidesInt);
            Console.WriteLine("---------------");
        }
        
        int diceUpperBound = diceSidesInt + 1;
        for (int x = diceNumberInt; x > 0; x--)
        {
            int dice = rnd.Next(1, diceUpperBound);
            if (seeDice)
            {
                Console.WriteLine(dice);   
            }
            value += dice;
        }

        if (seeDice)
        {
            Console.WriteLine("---------------");
        }
        
        if (run)
        {
            value += modifier;
            Console.WriteLine("You rolled: " + value);
            // Console.WriteLine(value);}
        }
        
        Console.ReadLine();
    }
}