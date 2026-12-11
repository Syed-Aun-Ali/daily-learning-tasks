using System;
using System.Collections.Generic;

Console.WriteLine("== Task 3: Inheritance, Interfaces, List<T>, Dictionary<K,V} ==");

// Dictionary to store users by email for fast lookup
var usersByEmail = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);

// List to hold projects and tasks
var projects = new List<Project>();
var tasks = new List<TaskItem>();

try
{
    var admin = new AdminUser(1, "Noman", "noman@example.com", "Engineering");
    var member = new MemberUser(2, "Bilal", "bilal@example.com", "Developer");

    usersByEmail[admin.Email] = admin;
    usersByEmail[member.Email] = member;

    var proj1 = new Project(101, "Task Tracker App", admin.Id);
    var proj2 = new Project(102, "API Cleanup", member.Id);

    projects.Add(proj1);
    projects.Add(proj2);

    var t1 = new TaskItem(501, proj1.Id, "Setup C# project", member.Id, "High");
    var t2 = new TaskItem(502, proj1.Id, "Add validation rules", admin.Id, "Medium");
    var t3 = new TaskItem(503, proj2.Id, "Fix null check bug", member.Id, "High");

    t1.MarkDone();
    tasks.Add(t1);
    tasks.Add(t2);
    tasks.Add(t3);

    Console.WriteLine("\n-- Users in Dictionary --");
    foreach (var pair in usersByEmail)
    {
        Console.WriteLine($"Key: {pair.Key} -> {pair.Value.GetSummary()}");
    }

    Console.WriteLine("\n-- Projects in List --");
    foreach (var p in projects)
    {
        Console.WriteLine(p.GetSummary());
    }

    Console.WriteLine("\n-- Tasks in List --");
    foreach (var t in tasks)
    {
        Console.WriteLine(t.GetSummary());
    }

    // Quick lookup test
    if (usersByEmail.TryGetValue("bilal@example.com", out var foundUser))
    {
        Console.WriteLine($"\nLookup hit: {foundUser.Name} ({foundUser.Role})");
    }

    // Interface usage example
    var printableItems = new List<ISummary> { admin, member, proj1, t1 };
    Console.WriteLine("\n-- Interface Summary --");
    foreach (var item in printableItems)
    {
        Console.WriteLine(item.GetSummary());
    }
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation error: {ex.Message}");
}

interface ISummary
{
    string GetSummary();
}

interface IValidatable
{
    void Validate();
}

abstract class BaseEntity : ISummary, IValidatable
{
    public int Id { get; }

    protected BaseEntity(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Id must be greater than zero.");
        }
        Id = id;
    }

    public abstract void Validate();
    public abstract string GetSummary();
}

class User : BaseEntity
{
    private string _name = "";
    private string _email = "";

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("User name cannot be empty.");
            }
            _name = value.Trim();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            {
                throw new ArgumentException("Valid email is required.");
            }
            _email = value.Trim().ToLower();
        }
    }

    public virtual string Role => "User";

    public User(int id, string name, string email) : base(id)
    {
        Name = name;
        Email = email;
        Validate();
    }

    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(_name))
        {
            throw new ArgumentException("Invalid user name.");
        }
        if (string.IsNullOrWhiteSpace(_email) || !_email.Contains("@"))
        {
            throw new ArgumentException("Invalid user email.");
        }
    }

    public override string GetSummary()
    {
        return $"[User #{Id}] {Name} <{Email}> - Role: {Role}";
    }
}

class AdminUser : User
{
    public string Department { get; set; }
    public override string Role => "Admin";

    public AdminUser(int id, string name, string email, string department)
        : base(id, name, email)
    {
        if (string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException("Department is required for admin.");
        }
        Department = department.Trim();
    }

    public override string GetSummary()
    {
        return $"[Admin #{Id}] {Name} <{Email}> - Dept: {Department}";
    }
}

class MemberUser : User
{
    public string Title { get; set; }
    public override string Role => "Member";

    public MemberUser(int id, string name, string email, string title)
        : base(id, name, email)
    {
        Title = string.IsNullOrWhiteSpace(title) ? "Staff" : title.Trim();
    }

    public override string GetSummary()
    {
        return $"[Member #{Id}] {Name} <{Email}> - {Title}";
    }
}

class Project : BaseEntity
{
    private string _title = "";
    public int OwnerId { get; }
    public bool IsActive { get; private set; }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
            {
                throw new ArgumentException("Project title must be at least 3 characters.");
            }
            _title = value.Trim();
        }
    }

    public Project(int id, string title, int ownerId) : base(id)
    {
        if (ownerId <= 0)
        {
            throw new ArgumentException("OwnerId must be valid.");
        }
        OwnerId = ownerId;
        Title = title;
        IsActive = true;
        Validate();
    }

    public void CloseProject()
    {
        IsActive = false;
    }

    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(_title) || _title.Trim().Length < 3)
        {
            throw new ArgumentException("Project title validation failed.");
        }
        if (OwnerId <= 0)
        {
            throw new ArgumentException("Project owner validation failed.");
        }
    }

    public override string GetSummary()
    {
        string status = IsActive ? "Active" : "Closed";
        return $"[Project #{Id}] {Title} (Owner #{OwnerId}) - {status}";
    }
}

class TaskItem : BaseEntity
{
    private string _title = "";
    private string _priority = "Medium";

    public int ProjectId { get; }
    public int AssigneeId { get; }
    public bool IsCompleted { get; private set; }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Task title cannot be empty.");
            }
            _title = value.Trim();
        }
    }

    public string Priority
    {
        get => _priority;
        set
        {
            string normalized = (value ?? "").Trim();
            if (normalized != "Low" && normalized != "Medium" && normalized != "High")
            {
                throw new ArgumentException("Priority must be Low, Medium, or High.");
            }
            _priority = normalized;
        }
    }

    public TaskItem(int id, int projectId, string title, int assigneeId, string priority = "Medium")
        : base(id)
    {
        if (projectId <= 0)
        {
            throw new ArgumentException("ProjectId must be greater than zero.");
        }
        if (assigneeId <= 0)
        {
            throw new ArgumentException("AssigneeId must be greater than zero.");
        }

        ProjectId = projectId;
        AssigneeId = assigneeId;
        Title = title;
        Priority = priority;
        IsCompleted = false;
        Validate();
    }

    public void MarkDone()
    {
        IsCompleted = true;
    }

    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(_title))
        {
            throw new ArgumentException("Task title is required.");
        }
        if (ProjectId <= 0 || AssigneeId <= 0)
        {
            throw new ArgumentException("Task references are invalid.");
        }
    }

    public override string GetSummary()
    {
        string state = IsCompleted ? "Done" : "Pending";
        return $"[Task #{Id}] {Title} | Proj #{ProjectId} | Assignee #{AssigneeId} | {Priority} | {state}";
    }
}