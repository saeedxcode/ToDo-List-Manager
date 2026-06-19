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