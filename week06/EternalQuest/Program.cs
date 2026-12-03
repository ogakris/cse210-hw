
using System;

namespace EternalQuest
{
    class Program
    {
        static void Main(string[] args)
        {
            GoalManager manager = new GoalManager();

            string choice = "";

            while (choice != "7")
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine("          ETERNAL QUEST");
                Console.WriteLine("=================================");
                Console.WriteLine($"Player Level: {manager.GetLevel()}");
                Console.WriteLine($"Total Points: {manager.GetScore()}");
                Console.WriteLine("=================================");

                Console.WriteLine("Menu Options:");
                Console.WriteLine("1. Create New Goal");
                Console.WriteLine("2. List Goals");
                Console.WriteLine("3. Record Goal Event");
                Console.WriteLine("4. Display Score");
                Console.WriteLine("5. Save Goals");
                Console.WriteLine("6. Load Goals");
                Console.WriteLine("7. Quit");

                Console.Write("\nSelect an option: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateGoal(manager);
                        break;

                    case "2":
                        manager.DisplayGoals();
                        break;

                    case "3":
                        manager.RecordGoalEvent();
                        break;

                    case "4":
                        Console.WriteLine($"\nYour total score is: {manager.GetScore()}");
                        Console.WriteLine($"Your current level is: {manager.GetLevel()}");
                        break;

                    case "5":
                        Console.Write("Enter filename: ");
                        string saveFile = Console.ReadLine();
                        manager.SaveGoals(saveFile);
                        break;

                    case "6":
                        Console.Write("Enter filename: ");
                        string loadFile = Console.ReadLine();
                        manager.LoadGoals(loadFile);
                        break;

                    case "7":
                        Console.WriteLine("Thank you for playing Eternal Quest. Hope you enjoyed it");
                        break;

                    default:
                        Console.WriteLine("Sorry, invalid option. Please try again.");
                        break;
                }

                if (choice != "7")
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }
        }

        static void CreateGoal(GoalManager manager)
        {
            Console.WriteLine("\nThe types of goals are:");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");

            Console.Write("\nWhich type of goal would you like to create? ");
            string type = Console.ReadLine();

            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("How many points is this goal worth? ");

            if (!int.TryParse(Console.ReadLine(), out int points) || points < 0)
            {
                Console.WriteLine("Please enter a valid non-negative number.");
                return;
            }

            Goal goal = null;

            if (type == "1")
            {
                goal = new SimpleGoal(name, description, points);
            }
            else if (type == "2")
            {
                goal = new EternalGoal(name, description, points);
            }
            else if (type == "3")
            {
                Console.Write("How many times must this goal be completed? ");

                if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
                {
                    Console.WriteLine("Please enter a valid positive number.");
                    return;
                }

                Console.Write("How many bonus points will you receive? ");

                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Please enter a valid non-negative number.");
                    return;
                }

                goal = new ChecklistGoal(name, description, points, target, bonus);
            }
            else
            {
                Console.WriteLine("Invalid goal type.");
                return;
            }

            manager.AddGoal(goal);

            Console.WriteLine("\nGoal created successfully!");
        }
    }
}
