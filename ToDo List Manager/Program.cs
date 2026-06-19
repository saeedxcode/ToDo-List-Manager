class Program
{
    private static List<Task> tasks = new List<Task>();
    private static int nextId = 1;

    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            ShowHeader();
            ShowStatistics();
            ShowMenu();

            string choice = Console.ReadLine();
            if (choice == "0")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n Goodbye! Have a productive day!");
                Console.ResetColor();
                Thread.Sleep(1500);
                break;
            }
        }


        static void ShowHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                    TODO LIST MANAGER                     ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void ShowStatistics()
        {
            int total = tasks.Count;
            int completed = tasks.Count(x => x.IsCompleted);
            int pending = total - completed;
            int progress = total > 0 ? (completed * 100) / total : 0;

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Stats: {total} total | {completed} completed | {pending} pending | {progress}% complete");
            Console.ResetColor();

            // Progress bar

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("   [");
            Console.ResetColor();

            int barWidth = 30;
            int filled = (progress * barWidth) / 100;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(new string('█', filled));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(new string('░', barWidth - filled));
            Console.Write($"] {progress}%\n\n");
            Console.ResetColor();
        }

        static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("┌──────────────────────────────────────────────────────────┐");
            Console.WriteLine("│   Main Menu                                              │");
            Console.WriteLine("├──────────────────────────────────────────────────────────┤");
            Console.WriteLine("│   1. Add New Task                                        │");
            Console.WriteLine("│   2. View All Tasks                                      │");
            Console.WriteLine("│   3. View Pending Tasks                                  │");
            Console.WriteLine("│   4. View Completed Tasks                                │");
            Console.WriteLine("│   5. Mark Task as Done                                   │");
            Console.WriteLine("│   6. Edit Task                                           │");
            Console.WriteLine("│   7. Delete Task                                         │");
            Console.WriteLine("│   8. Sort By Priority                                    │");
            Console.WriteLine("│   9. Clear All Tasks                                     │");
            Console.WriteLine("│   0. Exit                                                │");
            Console.WriteLine("└──────────────────────────────────────────────────────────┘");
            Console.ResetColor();
            Console.WriteLine();
        }


        Console.ReadKey();


    }
}