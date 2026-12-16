```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

var myApp = new TaskApp();
myApp.LoadStarterTasks();
await myApp.StartAsync();

// exercises 11 to 20

static async Task<string> PingServer(string name)
{
    await Task.Delay(120);
    return name + " is up";
}

static async Task<int> AddBonusPoints(int points, int extra)
{
    await Task.Delay(100);
    return points + extra;
}

static async Task<string[]> CheckTwoServices()
{
    var first = PingServer("API");
    var second = PingServer("Database");
    return await Task.WhenAll(first, second);
}

static async Task<string> TryLoadData(bool failIt)
{
    try
    {
        await Task.Delay(80);
        if (failIt)
        {
            throw new Exception("connection dropped");
        }
        return "data loaded";
    }
    catch (Exception e)
    {
        return "failed (" + e.Message + "), using default";
    }
}

static (bool hasUrgent, int finishedCount) CheckTaskStats(List<MyTask> list)
{
    bool urgent = false;
    int done = 0;

    foreach (var item in list)
    {
        if (item.Priority == "High")
        {
            urgent = true;
        }
        if (item.Done)
        {
            done++;
        }
    }

    return (urgent, done);
}

static string GetTitleById(List<MyTask> list, int taskId)
{
    var match = list.FirstOrDefault(t => t.Id == taskId);
    if (match == null)
    {
        return "not found";
    }
    return match.Title;
}

static List<MyTask> GetSlice(List<MyTask> list, int page, int size)
{
    if (page < 1)
    {
        page = 1;
    }
    return list.Skip((page - 1) * size).Take(size).ToList();
}

static Dictionary<string, int> CountByPerson(List<MyTask> list)
{
    var map = new Dictionary<string, int>();
    foreach (var t in list)
    {
        if (map.ContainsKey(t.Person))
        {
            map[t.Person] = map[t.Person] + 1;
        }
        else
        {
            map[t.Person] = 1;
        }
    }
    return map;
}

class SameTaskException : Exception
{
    public string NameOfTask { get; set; }

    public SameTaskException(string nameOfTask) : base("Duplicate task: " + nameOfTask)
    {
        NameOfTask = nameOfTask;
    }
}

class NoteItem
{
    public string ByWho { get; set; } = "";

    public virtual string ShowInfo()
    {
        return "Note by " + ByWho;
    }
}

class BugItem : NoteItem
{
    public int Level { get; set; }

    public override string ShowInfo()
    {
        return "Bug (level " + Level + ") by " + ByWho;
    }
}

class TaskFeatureItem : NoteItem
{
    public string Area { get; set; } = "";

    public override string ShowInfo()
    {
        return "Feature [" + Area + "] by " + ByWho;
    }
}

// console task app

class MyTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Person { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public bool Done { get; set; }
}

class TaskApp
{
    private List<MyTask> tasks = new List<MyTask>();
    private int idCounter = 1;

    public void LoadStarterTasks()
    {
        tasks.Add(new MyTask { Id = idCounter++, Title = "Setup git repo", Person = "Bilal", Priority = "High", Done = true });
        tasks.Add(new MyTask { Id = idCounter++, Title = "Make console menu", Person = "Noman", Priority = "High", Done = false });
        tasks.Add(new MyTask { Id = idCounter++, Title = "Practice LINQ", Person = "Amina", Priority = "Medium", Done = false });
        tasks.Add(new MyTask { Id = idCounter++, Title = "Try async delay", Person = "Bilal", Priority = "Low", Done = false });
    }

    public async Task StartAsync()
    {
        while (true)
        {
            Console.WriteLine("\n--- Task Menu ---");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. View tasks");
            Console.WriteLine("3. Mark done");
            Console.WriteLine("4. Remove task");
            Console.WriteLine("5. Sync tasks (async)");
            Console.WriteLine("6. Run ex 11-20");
            Console.WriteLine("0. Quit");
            Console.Write("Enter choice: ");

            string ch = Console.ReadLine() ?? "";
            ch = ch.Trim();

            try
            {
                if (ch == "1")
                {
                    CreateTask();
                }
                else if (ch == "2")
                {
                    ListAll();
                }
                else if (ch == "3")
                {
                    FinishTask();
                }
                else if (ch == "4")
                {
                    DeleteTask();
                }
                else if (ch == "5")
                {
                    await DoSync();
                }
                else if (ch == "6")
                {
                    await RunRemainingExercises();
                }
                else if (ch == "0")
                {
                    Console.WriteLine("Closing app.");
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong option.");
                }
            }
            catch (SameTaskException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error happened: " + ex.Message);
            }
        }
    }

    private void CreateTask()
    {
        Console.Write("Title: ");
        string title = (Console.ReadLine() ?? "").Trim();
        if (title == "")
        {
            Console.WriteLine("Title needed.");
            return;
        }

        foreach (var t in tasks)
        {
            if (t.Title.ToLower() == title.ToLower())
            {
                throw new SameTaskException(title);
            }
        }

        Console.Write("Assigned to: ");
        string person = (Console.ReadLine() ?? "").Trim();
        if (person == "")
        {
            person = "Nobody";
        }

        Console.Write("Priority (Low/Medium/High): ");
        string prio = FixPriority(Console.ReadLine() ?? "");

        var newTask = new MyTask();
        newTask.Id = idCounter++;
        newTask.Title = title;
        newTask.Person = person;
        newTask.Priority = prio;
        newTask.Done = false;

        tasks.Add(newTask);
        Console.WriteLine("Task saved.");
    }

    private void ListAll()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("List is empty.");
            return;
        }

        var ordered = tasks.OrderBy(t => t.Done).ThenBy(t => t.Id).ToList();
        Console.WriteLine();
        foreach (var t in ordered)
        {
            string status = t.Done ? "DONE" : "OPEN";
            Console.WriteLine($"[{t.Id}] {status} | {t.Priority} | {t.Title} ({t.Person})");
        }
    }

    private void FinishTask()
    {
        Console.Write("Task id: ");
        string raw = Console.ReadLine() ?? "";
        int id;
        if (!int.TryParse(raw, out id))
        {
            Console.WriteLine("Bad number.");
            return;
        }

        MyTask? found = null;
        foreach (var t in tasks)
        {
            if (t.Id == id)
            {
                found = t;
                break;
            }
        }

        if (found == null)
        {
            Console.WriteLine("Id not found.");
            return;
        }

        found.Done = true;
        Console.WriteLine("Done!");
    }

    private void DeleteTask()
    {
        Console.Write("Task id to delete: ");
        string raw = Console.ReadLine() ?? "";
        int id;
        if (!int.TryParse(raw, out id))
        {
            Console.WriteLine("Bad number.");
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            if (tasks[i].Id == id)
            {
                tasks.RemoveAt(i);
                Console.WriteLine("Deleted.");
                return;
            }
        }

        Console.WriteLine("Id not found.");
    }

    private async Task DoSync()
    {
        Console.WriteLine("Syncing...");
        await Task.Delay(500);
        int open = tasks.Where(t => !t.Done).Count();
        Console.WriteLine("Done syncing. Total: " + tasks.Count + ", Open: " + open);
    }

    private async Task RunRemainingExercises()
    {
        Console.WriteLine("\n-- Ex 11 to 20 --");

        string p = await PingServer("Auth");
        Console.WriteLine("11: " + p);

        int sc = await AddBonusPoints(50, 25);
        Console.WriteLine("12: " + sc);

        string[] res = await CheckTwoServices();
        Console.WriteLine("13: " + res[0] + ", " + res[1]);

        Console.WriteLine("14a: " + await TryLoadData(false));
        Console.WriteLine("14b: " + await TryLoadData(true));

        var info = CheckTaskStats(tasks);
        Console.WriteLine("15: hasHigh=" + info.hasUrgent + ", done=" + info.finishedCount);

        Console.WriteLine("16: " + GetTitleById(tasks, 2));

        var page = GetSlice(tasks, 1, 2);
        Console.WriteLine("17: count=" + page.Count);

        var counts = CountByPerson(tasks);
        foreach (var kv in counts)
        {
            Console.WriteLine("18: " + kv.Key + " -> " + kv.Value);
        }

        try
        {
            throw new SameTaskException("Setup git repo");
        }
        catch (SameTaskException ex)
        {
            Console.WriteLine("19: caught -> " + ex.NameOfTask);
        }

        List<NoteItem> notes = new List<NoteItem>();
        notes.Add(new BugItem { ByWho = "Bilal", Level = 1 });
        notes.Add(new TaskFeatureItem { ByWho = "Amina", Area = "Login" });
        foreach (var n in notes)
        {
            Console.WriteLine("20: " + n.ShowInfo());
        }
    }

    private string FixPriority(string val)
    {
        string v = val.Trim().ToLower();
        if (v == "high" || v == "h") return "High";
        if (v == "low" || v == "l") return "Low";
        return "Medium";
    }
}

```