using System;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;

public abstract class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _duration;
    private static readonly Random _random = new Random();

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public string Name { get { return _name; } }
    public int Duration { get { return _duration; } }
    public abstract void Run();

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n");
        Console.WriteLine(_description + "\n");
        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            if (int.TryParse(Console.ReadLine(), out _duration) && _duration > 0)
                break;
            Console.WriteLine("Please enter a positive whole number.");
        }
        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!!");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have completed {_duration} seconds of the {_name}.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    public void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };
        Stopwatch timer = Stopwatch.StartNew();
        long target = seconds * 1000L;
        int index = 0;
        while (timer.ElapsedMilliseconds < target)
        {
            Console.Write(frames[index]);
            Thread.Sleep((int)Math.Max(0, Math.Min(200L, target - timer.ElapsedMilliseconds)));
            Console.Write("\b \b");
            index = (index + 1) % frames.Length;
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            string number = i.ToString();
            Console.Write(number);
            Thread.Sleep(1000);
            foreach (char c in number) Console.Write("\b");
            Console.Write(new string(' ', number.Length));
            foreach (char c in number) Console.Write("\b");
        }
    }

    protected static int RemainingSeconds(Stopwatch timer, int duration)
    {
        return Math.Max(0, (int)Math.Ceiling(duration - timer.Elapsed.TotalSeconds));
    }

    // Draw without replacement, then refill the pool for the next cycle.
    protected string DrawRandom(List<string> source, List<string> remaining)
    {
        if (remaining.Count == 0) remaining.AddRange(source);
        int index = _random.Next(remaining.Count);
        string result = remaining[index];
        remaining.RemoveAt(index);
        return result;
    }
}
