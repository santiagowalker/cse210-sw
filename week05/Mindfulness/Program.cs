using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity ba = new BreathingActivity();
        ReflectingActivity ra = new ReflectingActivity();
        ListingActivity la = new ListingActivity();
        string choice = "";
        while (choice != "4")
        {
            Console.WriteLine("Menu Options: ");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine("Select a choice from the menu:");
            choice = Console.ReadLine();
            if (choice == "1")
            {
                ba.Run();
            }
            else if (choice == "2")
            {
                ra.Run();
            }
            else if (choice == "3")
            {
                la.Run();
            }
            else if (choice == "4")
            {
            }
            else
            {
                Console.WriteLine("Enter a valid option.");
            }
        }

    }
}