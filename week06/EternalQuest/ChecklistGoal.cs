
using System;

namespace EternalQuest
{
    public class ChecklistGoal : Goal
    {
        private int _amountCompleted;
        private int _target;
        private int _bonus;

        public ChecklistGoal(string name, string description, int points, int target, int bonus)
            : base(name, description, points)
        {
            _amountCompleted = 0;
            _target = target;
            _bonus = bonus;
        }

        public override int RecordEvent()
        {
            if (_amountCompleted < _target)
            {
                _amountCompleted++;

                int earnedPoints = GetPoints();

                if (_amountCompleted == _target)
                {
                    earnedPoints += _bonus;
                    Console.WriteLine("Congratulations! You completed your checklist goal!");
                    Console.WriteLine($"You earned an extra {_bonus} bonus points!");
                }

                return earnedPoints;
            }

            return 0;
        }

        public override bool IsComplete()
        {
            return _amountCompleted >= _target;
        }

        public override string GetDetailsString()
        {
            string status = IsComplete() ? "[X]" : "[ ]";

            return $"{status} {GetName()} ({GetDescription()}) -- Completed {_amountCompleted}/{_target} times";
        }

        public override string GetStringRepresentation()
        {
            return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_amountCompleted}|{_target}|{_bonus}";
        }
    }
}
