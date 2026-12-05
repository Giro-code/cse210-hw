using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    // Exceeding requirements:
    // 1. Random prompts and questions do not repeat until their pool is exhausted.
    // 2. Completed sessions are saved in a persistent log and loaded on startup.
    // 3. The menu displays activity counts and total practice time.
    // 4. Duration and menu input are validated; listing ends without waiting for Enter.
    private const string LogPath = "mindfulness_log.txt";
    private static readonly List<string> _history = new List<string>();

    static void Main(string[] args)
    {
        LoadHistory();
        Activity breathing = new BreathingActivity();
        Activity reflecting = new ReflectingActivity();
        Activity listing = new ListingActivity();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.WriteLine("  5. View activity statistics");
            Console.Write("Select a choice from the menu: ");
            string choice = Console.ReadLine();
            Activity selected = null;
            switch (choice)
            {
                case "1": selected = breathing; break;
                case "2": selected = reflecting; break;
                case "3": selected = listing; break;
                case "4": Console.WriteLine("Thank you for practicing mindfulness!"); return;
                case "5": DisplayStatistics(); break;
                case null: return;
                default:
                    Console.WriteLine("Invalid option. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
            if (selected != null)
            {
                selected.Run();
                SaveSession(selected);
            }
        }
    }

    private static void LoadHistory()
    {
        try
        {
            if (File.Exists(LogPath)) _history.AddRange(File.ReadAllLines(LogPath));
        }
        catch (IOException) { WarnAboutLog(); }
        catch (UnauthorizedAccessException) { WarnAboutLog(); }
    }

    private static void SaveSession(Activity activity)
    {
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}|{activity.Name}|{activity.Duration}";
        _history.Add(entry);
        try { File.AppendAllText(LogPath, entry + Environment.NewLine); }
        catch (IOException) { WarnAboutLog(); }
        catch (UnauthorizedAccessException) { WarnAboutLog(); }
    }

    private static void WarnAboutLog()
    {
        Console.WriteLine("The history file could not be accessed. Press Enter to continue.");
        Console.ReadLine();
    }

    private static void DisplayStatistics()
    {
        int breathing = 0, reflecting = 0, listing = 0;
        long seconds = 0;
        foreach (string entry in _history)
        {
            string[] parts = entry.Split('|');
            if (parts.Length != 3 || !int.TryParse(parts[2], out int duration) || duration <= 0) continue;
            switch (parts[1])
            {
                case "Breathing Activity": breathing++; break;
                case "Reflecting Activity": reflecting++; break;
                case "Listing Activity": listing++; break;
                default: continue;
            }
            seconds += duration;
        }
        Console.Clear();
        Console.WriteLine("Mindfulness Statistics\n");
        Console.WriteLine($"Breathing sessions: {breathing}");
        Console.WriteLine($"Reflecting sessions: {reflecting}");
        Console.WriteLine($"Listing sessions: {listing}");
        Console.WriteLine($"Total sessions: {breathing + reflecting + listing}");
        Console.WriteLine($"Total practice time: {seconds / 60} minutes and {seconds % 60} seconds");
        Console.WriteLine("\nPress Enter to return to the menu.");
        Console.ReadLine();
    }
}
