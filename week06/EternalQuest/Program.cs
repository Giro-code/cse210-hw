// Extra features: The player gains a level every 500 points and receives
// a rank based on their level. The program announces new levels and
// celebrates completed goals. Invalid input is also handled.
class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
