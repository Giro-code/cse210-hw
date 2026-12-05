using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private int _count;
    private readonly List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };
    private readonly List<string> _remainingPrompts = new List<string>();

    public ListingActivity() : base("Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.") { }

    public override void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("List as many responses as you can to the following prompt:\n");
        GetRandomPrompt();
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine("\nEnter each response and press Enter.");
        List<string> items = GetListFromUser();
        _count = items.Count;
        Console.WriteLine($"You listed {_count} items!");
        DisplayEndingMessage();
    }

    public void GetRandomPrompt()
    {
        Console.WriteLine("--- " + DrawRandom(_prompts, _remainingPrompts) + " ---");
    }

    public List<string> GetListFromUser()
    {
        List<string> items = new List<string>();
        StringBuilder current = new StringBuilder();
        Stopwatch timer = Stopwatch.StartNew();
        Console.Write("> ");
        // Read keys without blocking so the session ends even if Enter is never pressed.
        while (timer.Elapsed.TotalSeconds < Duration)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(25);
                continue;
            }
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (timer.Elapsed.TotalSeconds >= Duration) break;
            if (key.Key == ConsoleKey.Enter)
            {
                if (!string.IsNullOrWhiteSpace(current.ToString())) items.Add(current.ToString().Trim());
                current.Clear();
                Console.Write("\n> ");
            }
            else if (key.Key == ConsoleKey.Backspace && current.Length > 0)
            {
                current.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                current.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }
        Console.WriteLine("\nTime is up!");
        return items;
    }
}
