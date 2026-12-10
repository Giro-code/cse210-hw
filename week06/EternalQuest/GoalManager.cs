using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    public void Start()
    {
        while (true)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:\n  1. Create New Goal\n  2. List Goals\n  3. Save Goals\n  4. Load Goals\n  5. Record Event\n  6. Quit");
            Console.Write("Select a choice: ");
            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordEvent(); break;
                case "6": case null: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private int GetLevel() => _score / 500 + 1;

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        string rank = level >= 10 ? "Master" : level >= 5 ? "Explorer" : "Beginner";
        Console.WriteLine($"\nYou have {_score} points. Level {level} - {rank}");
        Console.WriteLine($"Points until next level: {500 - _score % 500}");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        if (_goals.Count == 0) Console.WriteLine("No goals yet.");
        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
    }

    private string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private int ReadNumber(string prompt, int min, int max = 1000000)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null) throw new EndOfStreamException();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Enter a number between {min} and {max}.");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("1. Simple Goal\n2. Eternal Goal\n3. Checklist Goal");
        int type = ReadNumber("Goal type: ", 1, 3);
        string name = ReadText("Name: ");
        string description = ReadText("Description: ");
        int points = ReadNumber("Points: ", 1);
        if (type == 1) _goals.Add(new SimpleGoal(name, description, points));
        else if (type == 2) _goals.Add(new EternalGoal(name, description, points));
        else
        {
            int target = ReadNumber("Times required: ", 1);
            int bonus = ReadNumber("Bonus points: ", 0);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        Console.WriteLine("Goal created.");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal first.");
            return;
        }
        ListGoalNames();
        Goal goal = _goals[ReadNumber("Which goal did you accomplish? ", 1, _goals.Count) - 1];
        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }
        int oldLevel = GetLevel();
        int earned = goal.RecordEvent();
        _score += earned;
        Console.WriteLine($"Congratulations! You earned {earned} points.");
        if (goal.IsComplete()) Console.WriteLine("*** GOAL COMPLETED! ***");
        if (GetLevel() > oldLevel) Console.WriteLine($"*** LEVEL UP! Level {GetLevel()} ***");
    }

    public void SaveGoals()
    {
        string filename = ReadText("Filename: ");
        try
        {
            using StreamWriter writer = new StreamWriter(filename);
            writer.WriteLine(_score);
            foreach (Goal goal in _goals) writer.WriteLine(goal.GetStringRepresentation());
            Console.WriteLine("Goals saved.");
        }
        catch (Exception ex) { Console.WriteLine($"Could not save: {ex.Message}"); }
    }

    public void LoadGoals()
    {
        string filename = ReadText("Filename: ");
        try
        {
            string[] lines = File.ReadAllLines(filename);
            int score = int.Parse(lines[0]);
            if (score < 0) throw new FormatException("Invalid score.");
            List<Goal> loaded = new List<Goal>();
            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                string name = Uri.UnescapeDataString(parts[1]);
                string description = Uri.UnescapeDataString(parts[2]);
                int points = int.Parse(parts[3]);
                if (points < 1 || points > 1000000) throw new FormatException("Invalid points.");
                switch (parts[0])
                {
                    case "SimpleGoal":
                        loaded.Add(new SimpleGoal(name, description, points, bool.Parse(parts[4])));
                        break;
                    case "EternalGoal":
                        loaded.Add(new EternalGoal(name, description, points));
                        break;
                    case "ChecklistGoal":
                        int target = int.Parse(parts[4]);
                        int bonus = int.Parse(parts[5]);
                        int completed = int.Parse(parts[6]);
                        if (target < 1 || bonus < 0 || bonus > 1000000 || completed < 0 || completed > target)
                            throw new FormatException("Invalid checklist progress.");
                        loaded.Add(new ChecklistGoal(name, description, points, target, bonus, completed));
                        break;
                    default: throw new FormatException("Unknown goal type.");
                }
            }
            _goals = loaded;
            _score = score;
            Console.WriteLine("Goals loaded.");
        }
        catch (Exception ex) { Console.WriteLine($"Could not load: {ex.Message}"); }
    }
}
