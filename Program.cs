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

        Console.Write("Welcome to the Dice Rolling program! Please, select how many dice you want to roll: ");
        string? input = Console.ReadLine();
        int diceNumberInt = 0;
        int diceSidesInt = 0;
        bool success = int.TryParse(input, out diceNumberInt);

        if (success == false)
        {
            Console.WriteLine(input + " is not an integer. Please start the program again.");
            run = false;
        }
        else
        {
            Console.Write("Now please select, how many sides does your die have: ");
            input = Console.ReadLine();
            success = int.TryParse(input, out diceSidesInt);
        }
        

        if (success == false && run == true) 
        {
            Console.WriteLine(input + " is not an integer. Please start the program again.");
            run = false;
        }
        else if (run == true)
        {
            Console.Write("Do you want to see separate rolls? (y / n): ");
            string? seeDiceStr = Console.ReadLine();

            if (seeDiceStr == "y")
            {
                seeDice = true;
            }        
        }

        if (run == true)
        {
            Console.WriteLine("Rolling " + diceNumberInt + "d" + diceSidesInt);
            Console.WriteLine("---------------");
        }
        
        int diceUpperBound = diceSidesInt + 1;
        for (int x = diceNumberInt; x > 0; x--)
        {
            int dice = rnd.Next(1, diceUpperBound);
            if (seeDice == true)
            {
                Console.WriteLine(dice);   
            }
            value += dice;
        }

        if (seeDice == true)
        {
            Console.WriteLine("---------------");
        }
        
        if (run == true)
        {
            Console.WriteLine("You rolled: " + value);
            // Console.WriteLine(value);}
        }
        
        Console.ReadLine();
    }
}