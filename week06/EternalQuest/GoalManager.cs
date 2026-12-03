using System.ComponentModel;
using System.Runtime.CompilerServices;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }
    public void Start()
    {
        string userChoice = "";
        while (userChoice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit\n");
            Console.WriteLine("Select a choice from the menu:");
            userChoice = Console.ReadLine();
            if (userChoice == "1")
            {
                CreateGoal();
            }
            else if (userChoice == "2")
            {
                ListGoalDetails();
            }
            else if (userChoice == "3")
            {
                SaveGoals();
            }
            else if (userChoice == "4")
            {
                LoadGoals();
            }
            else if (userChoice == "5")
            {
                RecordEvent();
            }
            else if (userChoice == "6")
            {

            }
            else
            {
                Console.WriteLine("Enter a valid option.");
            }
        }
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }
    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        int number = 1;
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.GetShortName()}");
            number += 1;
        }
    }
    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        int number = 1;
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.GetDetailsString()}");
            number += 1;
        }
    }
    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.WriteLine("Which type of goal would you like to create?");
        string goalChoice = Console.ReadLine();
        Console.WriteLine("What is the name of your goal?");
        string goalName = Console.ReadLine();
        Console.WriteLine("What is a short description of it?");
        string goalDescription = Console.ReadLine();
        Console.WriteLine("What is the amount of points associated with this goal?");
        string goalPoints = Console.ReadLine();
        if (goalChoice == "3")
        {
            Console.WriteLine("How many times does this goal need to be accomplished?");
            int goalAmmount = int.Parse(Console.ReadLine());
            Console.WriteLine("What is the bonus for accomplishing it that many times?");
            int goalBonus = int.Parse(Console.ReadLine());
            ChecklistGoal checklist = new ChecklistGoal(goalName, goalDescription, goalPoints, goalAmmount, goalBonus);
            _goals.Add(checklist);
        }
        else if (goalChoice == "1")
        {
            SimpleGoal simple = new SimpleGoal(goalName, goalDescription, goalPoints);
            _goals.Add(simple);
        }
        else if (goalChoice == "2")
        {
            EternalGoal eternal = new EternalGoal(goalName, goalDescription, goalPoints);
            _goals.Add(eternal);
        }
        else
        {
            Console.WriteLine("Enter a valid option.");
        }
    }
    public void RecordEvent()
    {
        ListGoalNames();
        Console.WriteLine("Which goal did you accomplish?");
        int goalAccomplished = int.Parse(Console.ReadLine());
        int index = goalAccomplished - 1;
        Goal goal = _goals[index];
        int points = int.Parse(goal.GetPoints());
        if (goal.IsComplete() == false)
        {
            goal.RecordEvent();
            if (goal.IsComplete() == true)
            {
                points += goal.GetBonus();
            }
            Console.WriteLine($"Congratulations! You have earned {points}");
            _score += points;
        }
        else
        {
            Console.WriteLine("This goal is already complete.");
        }
        DisplayPlayerInfo();
    }
    public void SaveGoals()
    {
        Console.WriteLine("What is the filename for the goal file?");
        string filename = Console.ReadLine();
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }
    public void LoadGoals()
    {
        Console.WriteLine("What is the filename for the goal file?");
        string filename = Console.ReadLine();
        string[] lines = File.ReadAllLines(filename);
        _score = int.Parse(lines[0]);
        _goals.Clear();
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split(':', 2);
            string goalType = parts[0];
            string goalInfo = parts[1];
            string[] values = goalInfo.Split(",");
            string name = values[0];
            string description = values[1];
            string points = values[2];
            if (goalType == "EternalGoal")
            {
                EternalGoal eternalGoal = new EternalGoal(name, description, points);
                _goals.Add(eternalGoal);
            }
            else if (goalType == "SimpleGoal")
            {
                bool isComplete = bool.Parse(values[3]);
                SimpleGoal simpleGoal = new SimpleGoal(name, description, points);
                if (isComplete == true)
                {
                    simpleGoal.RecordEvent();
                }
                _goals.Add(simpleGoal);
            }
            else if (goalType == "ChecklistGoal")
            {
                int bonus = int.Parse(values[3]);
                int target = int.Parse(values[4]);
                int amountCompleted = int.Parse(values[5]);
                ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, target, bonus);
                for (int j = 0; j < amountCompleted; j++)
                {
                    checklistGoal.RecordEvent();
                }
                _goals.Add(checklistGoal);
            }

        }
    }
}