
using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest
{
    public class GoalManager
    {
        /*demonstrating polymorphism*/
        private List<Goal> _goals;
        private int _score;

        public GoalManager()
        {
            _goals = new List<Goal>();
            _score = 0;
        }

        public int GetScore()
        {
            return _score;
        }

        public List<Goal> GetGoals()
        {
            return _goals;
        }

        public void AddGoal(Goal goal)
        {
            _goals.Add(goal);
        }

        public void DisplayGoals()
        {
            Console.WriteLine("\nYour Goals:");

            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
            }
        }

        public void RecordGoalEvent()
        {
            DisplayGoals();

            if (_goals.Count == 0)
            {
                Console.WriteLine("You don't have any goals yet.");
                return;
            }

            Console.Write("\nWhich goal did you accomplish? ");
            if (!int.TryParse(Console.ReadLine(), out int choice) ||
                choice < 1 || choice > _goals.Count)
            {
                Console.WriteLine("Invalid goal selection.");
                return;
            }

            Goal selectedGoal = _goals[choice - 1];

            int pointsEarned = selectedGoal.RecordEvent();

            _score += pointsEarned;

            if (pointsEarned > 0)
            {
                Console.WriteLine($"Congratulations! You earned {pointsEarned} points!");

                if (_score / 1000 > (_score - pointsEarned) / 1000)
                {
                    Console.WriteLine("LEVEL UP! You reached a new level!");
                }
            }
            else
            {
                Console.WriteLine("This goal has already been completed.");
            }

            Console.WriteLine($"Your total score is {_score}.");
        }

        public void SaveGoals(string filename)
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }

        public void LoadGoals(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine("Save file not found.");
                return;
            }

            _goals.Clear();

            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0 || !int.TryParse(lines[0], out _score))
            {
                Console.WriteLine("Invalid save file.");
                _score = 0;
                return;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts[0] == "SimpleGoal")
                {
                    SimpleGoal goal = new SimpleGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])
                    );

                    if (bool.Parse(parts[4]))
                    {
                        goal.RecordEvent();
                    }

                    _goals.Add(goal);
                }
                else if (parts[0] == "EternalGoal")
                {
                    EternalGoal goal = new EternalGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])
                    );

                    _goals.Add(goal);
                }
                else if (parts[0] == "ChecklistGoal")
                {
                    ChecklistGoal goal = new ChecklistGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        int.Parse(parts[5]),
                        int.Parse(parts[6])
                    );

                    int completed = int.Parse(parts[4]);

                    for (int j = 0; j < completed; j++)
                    {
                        goal.RecordEvent();
                    }

                    _goals.Add(goal);
                }
            }

            Console.WriteLine("Goals loaded successfully!");
        }

        public int GetLevel()
        {
            return (_score / 1000) + 1;
        }
    }
}
