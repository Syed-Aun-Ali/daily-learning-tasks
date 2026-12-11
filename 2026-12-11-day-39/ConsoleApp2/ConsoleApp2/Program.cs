using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("== Task 4: Menu-Driven Console Task Manager ==");

var manager = new TaskManager();
manager.SeedSampleData();

bool running = true;
while (running)
{
    Console.WriteLine("\n--- Menu ---");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. List All Tasks (Ordered by Priority)");
    Console.WriteLine("3. Filter Tasks by Status / Priority (Where)");
    Console.WriteLine("4. Group Tasks by Status or Priority (GroupBy)");
    Console.WriteLine("5. Task Title & Assignee Report (Select)");
    Console.WriteLine("6. Mark Task Completed");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    string input = (Console.ReadLine() ?? "").Trim();

    try
    {
        switch (input)
        {
            case "1":
                Console.Write("Task Title: ");
                string title = Console.ReadLine() ?? "";

                Console.Write("Assignee Name: ");
                string assignee = Console.ReadLine() ?? "";

                Console.Write("Priority (Low / Medium / High): ");
                string priority = Console.ReadLine() ?? "";

                var created = manager.AddTask(title, assignee, priority);
                Console.WriteLine($"Added #{created.Id}: {created.Title} [{created.Priority}] -> {created.Assignee}");
                break;

            case "2":
                var ordered = manager.GetTasksOrderedByPriority();
                PrintTaskList(ordered);
                break;

            case "3":
                Console.Write("Filter by (status / priority): ");
                string mode = (Console.ReadLine() ?? "").Trim().ToLower();

                if (mode == "status")
                {
                    Console.Write("Status (Pending / Done): ");
                    string status = Console.ReadLine() ?? "";
                    PrintTaskList(manager.FilterByStatus(status));
                }
                else if (mode == "priority")
                {
                    Console.Write("Priority (Low / Medium / High): ");
                    string prio = Console.ReadLine() ?? "";
                    PrintTaskList(manager.FilterByPriority(prio));
                }
                else
                {
                    throw new InvalidTaskInputException("Enter 'status' or 'priority'.");
                }
                break;

            case "4":
                Console.Write("Group by (status / priority): ");
                string groupBy = (Console.ReadLine() ?? "").Trim().ToLower();

                if (groupBy == "status")
                {
                    foreach (var grp in manager.GroupByStatus())
                    {
                        Console.WriteLine($"\n[{grp.Key}] ({grp.Count()})");
                        foreach (var t in grp)
                        {
                            Console.WriteLine($"  #{t.Id} - {t.Title} ({t.Assignee}, {t.Priority})");
                        }
                    }
                }
                else if (groupBy == "priority")
                {
                    foreach (var grp in manager.GroupByPriority())
                    {
                        Console.WriteLine($"\n[Priority: {grp.Key}] ({grp.Count()})");
                        foreach (var t in grp)
                        {
                            Console.WriteLine($"  #{t.Id} - {t.Title} ({t.Assignee}, {t.Status})");
                        }
                    }
                }
                else
                {
                    throw new InvalidTaskInputException("Enter 'status' or 'priority'.");
                }
                break;

            case "5":
                var projections = manager.GetTitleAndAssigneeReport();
                Console.WriteLine("\n-- Task Projections (Select) --");
                foreach (var row in projections)
                {
                    Console.WriteLine($"{row.Label} | Status: {row.Status}");
                }
                break;

            case "6":
                Console.Write("Enter Task Id to complete: ");
                string idText = Console.ReadLine() ?? "";
                if (!int.TryParse(idText, out int taskId))
                {
                    throw new InvalidTaskInputException("Task Id must be a valid number.");
                }

                manager.CompleteTask(taskId);
                Console.WriteLine($"Task #{taskId} marked as Done.");
                break;

            case "0":
                running = false;
                Console.WriteLine("Exiting...");
                break;

            default:
                throw new InvalidTaskInputException("Invalid menu choice. Pick 0 to 6.");
        }
    }
    catch (InvalidTaskInputException ex)
    {
        Console.WriteLine($"Input Error: {ex.Message}");
    }
    catch (TaskNotFoundException ex)
    {
        Console.WriteLine($"Not Found: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected Error: {ex.Message}");
    }
}

static void PrintTaskList(IEnumerable<TaskRecord> items)
{
    var list = items.ToList();
    if (list.Count == 0)
    {
        Console.WriteLine("No matching tasks.");
        return;
    }

    Console.WriteLine();
    foreach (var t in list)
    {
        Console.WriteLine($"#{t.Id} | {t.Title} | Assignee: {t.Assignee} | Priority: {t.Priority} | Status: {t.Status}");
    }
}

class InvalidTaskInputException : Exception
{
    public InvalidTaskInputException(string message) : base(message) { }
}

class TaskNotFoundException : Exception
{
    public int TaskId { get; }

    public TaskNotFoundException(int taskId)
        : base($"Task with Id {taskId} was not found.")
    {
        TaskId = taskId;
    }
}

class TaskRecord
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Assignee { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Pending";
}

class TaskManager
{
    private readonly List<TaskRecord> _tasks = new List<TaskRecord>();
    private int _nextId = 1;

    public void SeedSampleData()
    {
        AddTask("Design database schema", "Noman", "High");
        AddTask("Write unit tests", "Bilal", "Medium");
        AddTask("Update README notes", "Amina", "Low");
        var first = _tasks.FirstOrDefault();
        if (first != null)
        {
            first.Status = "Done";
        }
    }

    public TaskRecord AddTask(string title, string assignee, string priority)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length < 3)
        {
            throw new InvalidTaskInputException("Task title must be at least 3 characters.");
        }

        if (string.IsNullOrWhiteSpace(assignee))
        {
            throw new InvalidTaskInputException("Assignee name is required.");
        }

        string normalizedPrio = NormalizePriority(priority);

        var record = new TaskRecord
        {
            Id = _nextId++,
            Title = title.Trim(),
            Assignee = assignee.Trim(),
            Priority = normalizedPrio,
            Status = "Pending"
        };

        _tasks.Add(record);
        return record;
    }

    public void CompleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            throw new TaskNotFoundException(id);
        }

        task.Status = "Done";
    }

    public IEnumerable<TaskRecord> GetTasksOrderedByPriority()
    {
        return _tasks
            .OrderBy(t => PriorityRank(t.Priority))
            .ThenBy(t => t.Id);
    }

    public IEnumerable<TaskRecord> FilterByStatus(string status)
    {
        string clean = (status ?? "").Trim();
        if (!clean.Equals("Pending", StringComparison.OrdinalIgnoreCase) &&
            !clean.Equals("Done", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidTaskInputException("Status must be Pending or Done.");
        }

        return _tasks.Where(t => t.Status.Equals(clean, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<TaskRecord> FilterByPriority(string priority)
    {
        string normalized = NormalizePriority(priority);
        return _tasks.Where(t => t.Priority == normalized);
    }

    public IEnumerable<IGrouping<string, TaskRecord>> GroupByStatus()
    {
        return _tasks.GroupBy(t => t.Status);
    }

    public IEnumerable<IGrouping<string, TaskRecord>> GroupByPriority()
    {
        return _tasks
            .GroupBy(t => t.Priority)
            .OrderBy(g => PriorityRank(g.Key));
    }

    public IEnumerable<(string Label, string Status)> GetTitleAndAssigneeReport()
    {
        return _tasks.Select(t => ($"{t.Title} ({t.Assignee})", t.Status));
    }

    private static string NormalizePriority(string priority)
    {
        string clean = (priority ?? "").Trim().ToLower();
        return clean switch
        {
            "low" => "Low",
            "medium" => "Medium",
            "high" => "High",
            _ => throw new InvalidTaskInputException("Priority must be Low, Medium, or High.")
        };
    }

    private static int PriorityRank(string priority)
    {
        return priority switch
        {
            "High" => 1,
            "Medium" => 2,
            "Low" => 3,
            _ => 99
        };
    }
}