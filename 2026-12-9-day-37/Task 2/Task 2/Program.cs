Console.WriteLine("--- OOP Basics Practice ---");

// Quick demo of classes, constructors, properties, and methods
var student = new Student("Tariq", 88);
student.SayHello();

var book1 = new Book();
var book2 = new Book("C# Essentials", 240);
Console.WriteLine($"Books: {book1.Title} ({book1.Pages} pages), {book2.Title} ({book2.Pages} pages)");

var account = new BankAccount("Amina", 1500m);
account.AddMoney(500m);
Console.WriteLine($"{account.Owner}'s balance: {account.Balance:F2}");

var calc = new Calculator();
Console.WriteLine($"Sum: {calc.Add(4, 6)}, Avg: {calc.GetAverage(new[] { 80, 90, 100 }):F1}");

Console.WriteLine("\n--- 5 OOP Exercises ---");

// 1. Product
var item = new Product("USB-C Cable", 650m, 12);
Console.WriteLine($"1) {item.Name} total value = {item.GetTotalValue():F2}");

// 2. Rectangle
var rect = new Rectangle(4, 5);
Console.WriteLine($"2) Start area = {rect.Area}");
rect.Scale(2);
Console.WriteLine($"   After scale x2 = {rect.Area}");

// 3. Temperature
var temp = new Temperature(-500); // should clamp to -273.15
Console.WriteLine($"3) Celsius = {temp.Celsius}, Fahrenheit = {temp.ToFahrenheit():F1}");

// 4. Counter
var counter = new Counter(2);
counter.Increment();
counter.Decrement();
Console.WriteLine($"4) Count after +1 and -1 = {counter.Count}");
counter.Reset();
Console.WriteLine($"   After reset = {counter.Count}");

// 5. StudentGrade
var sPass = new StudentGrade("Bilal", 76);
var sFail = new StudentGrade("Zara", 42);
Console.WriteLine($"5) {sPass.StudentName}: {sPass.GetStatus()} | {sFail.StudentName}: {sFail.GetStatus()}");

class Student
{
    public string Name { get; set; }
    public int Score { get; set; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }

    public void SayHello()
    {
        Console.WriteLine($"Hi, I'm {Name} and my score is {Score}.");
    }
}

class Book
{
    public string Title { get; set; }
    public int Pages { get; set; }

    public Book()
    {
        Title = "Untitled";
        Pages = 1;
    }

    public Book(string title, int pages)
    {
        Title = title;
        Pages = pages > 0 ? pages : 1;
    }
}

class BankAccount
{
    private decimal _balance;

    public string Owner { get; }

    public decimal Balance
    {
        get => _balance;
        private set
        {
            if (value >= 0)
            {
                _balance = value;
            }
        }
    }

    public BankAccount(string owner, decimal openingBalance)
    {
        Owner = owner;
        _balance = openingBalance >= 0 ? openingBalance : 0m;
    }

    public void AddMoney(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
    }
}

class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public double GetAverage(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        int total = 0;
        foreach (int num in values)
        {
            total += num;
        }

        return (double)total / values.Length;
    }
}

// Exercise 1
class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }

    public decimal GetTotalValue()
    {
        return Price * Stock;
    }
}

// Exercise 2
class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }

    public double Area => Width * Height;

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public void Scale(double factor)
    {
        Width *= factor;
        Height *= factor;
    }
}

// Exercise 3
class Temperature
{
    private const double MinCelsius = -273.15;
    private double _celsius;

    public double Celsius
    {
        get => _celsius;
        set => _celsius = value < MinCelsius ? MinCelsius : value;
    }

    public Temperature(double celsius)
    {
        Celsius = celsius;
    }

    public double ToFahrenheit()
    {
        return Celsius * 9.0 / 5.0 + 32.0;
    }
}

// Exercise 4
class Counter
{
    public int Count { get; private set; }

    public Counter(int initialValue = 0)
    {
        Count = initialValue > 0 ? initialValue : 0;
    }

    public void Increment()
    {
        Count++;
    }

    public void Decrement()
    {
        if (Count > 0)
        {
            Count--;
        }
    }

    public void Reset()
    {
        Count = 0;
    }
}

// Exercise 5
class StudentGrade
{
    public string StudentName { get; set; }
    public double Marks { get; set; }

    public StudentGrade(string studentName, double marks)
    {
        StudentName = studentName;
        Marks = marks;
    }

    public string GetStatus()
    {
        return Marks >= 50 ? "Passed" : "Failed";
    }
}