using System;
namespace DndDice;
public class Dice {
    static void Main() 
    {
        // Console.WriteLine("Hello World!");

        Random rnd = new Random();

        Console.Write("Welcome to the Dice Rolling program! Please, select how many dice you want to roll: ");
        string? input = Console.ReadLine();
        int diceNumberInt;
        bool success = int.TryParse(input, out diceNumberInt);

        if (success)
        {
            int value = 0;
            Console.Write("Now please select, how many sides does your die have: ");
            input = Console.ReadLine();
            int diceSidesInt;
            success = int.TryParse(input, out diceSidesInt);

            if (success) {
                Console.Write("Do you want to see separate rolls? (y / n): ");
                string? seeDiceStr = Console.ReadLine();
            
                bool seeDice = false;

                if (seeDiceStr == "y")
                {
                    seeDice = true;
                }

                Console.WriteLine("Rolling " + diceNumberInt + "d" + diceSidesInt);
                Console.WriteLine("---------------");
                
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
                Console.WriteLine("You rolled: " + value);
                // Console.WriteLine(value);}
            }

            else
            {
                Console.WriteLine(input + " is not an integer. Please start the program again.");
            }
        }

        else
        {
            Console.WriteLine(input + " is not an integer. Please start the program again.");
        }

        Console.ReadLine();
    }
}