using ToDo_List_Manager;
using Task = ToDo_List_Manager.Task;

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
            
            HandleChoice(choice);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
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

        static void AddNewTask()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n Add New Task");
            Console.WriteLine(new string('=' , 50));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Title: ");
            Console.ResetColor();
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Title cannot empty! Please enter valid Title");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Description (optional): ");
            Console.ResetColor();
            string description = Console.ReadLine();


            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Priority (1. Low, 2. Medium, 3. High");
            Console.ResetColor();
            Priority priority = GetPriority();

            Task newTask = new Task
            {
                Id = nextId++,
                Title = title,
                Description = description,
                Priority = priority,
                IsCompleted = false,
                CreatedOn = DateTime.Now
            };

            tasks.Add(newTask);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n Task '{title}' added successfully! (ID: {newTask.Id}");
            Console.ResetColor();
        }

        static Priority GetPriority()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Choose (1-3): ");
                Console.ResetColor();

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        return Priority.Low;
                    case "2":
                        return Priority.Medium;
                    case "3":
                        return Priority.High;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice! Please enter 1, 2, or 3.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        static void ViewAllTasks(){}
        static void ViewPendingTasks(){}
        static void ViewCompletedTasks(){}
        static void MarkTaskAsDone(){}
        static void EditTask(){}
        static void DeleteTask(){}
        static void SortByPriority(){}
        static void ClearAllTasks(){}

        static void HandleChoice(string choice)
        {
            switch (choice)
            {
                case "1":
                    AddNewTask();
                    break;
                case "2":
                    ViewAllTasks();
                    break;
                case "3":
                    ViewPendingTasks();
                    break;
                case "4":
                    ViewCompletedTasks();
                    break;
                case "5":
                    MarkTaskAsDone();
                    break;
                case "6":
                    EditTask();
                    break;
                case "7":
                    DeleteTask();
                    break;
                case "8":
                    SortByPriority();
                    break;
                case "9":
                    ClearAllTasks();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice! Please try again.");
                    Console.ResetColor();
                    break;
            }
        }


    }
}