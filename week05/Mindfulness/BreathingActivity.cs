using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing Activity",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.") { }

    public override void Run()
    {
        DisplayStartingMessage();
        Stopwatch timer = Stopwatch.StartNew();
        while (RemainingSeconds(timer, Duration) > 0)
        {
            Console.Write("\nBreathe in... ");
            ShowCountDown(Math.Min(4, RemainingSeconds(timer, Duration)));
            if (RemainingSeconds(timer, Duration) == 0) break;
            Console.Write("\nBreathe out... ");
            ShowCountDown(Math.Min(6, RemainingSeconds(timer, Duration)));
            Console.WriteLine();
        }
        DisplayEndingMessage();
    }
}
