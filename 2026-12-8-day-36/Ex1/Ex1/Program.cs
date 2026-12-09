// ==========================================
// 1. VARIABLES & DATA TYPES
// ==========================================
int age = 22;
double price = 19.99;
decimal balance = 1500.50m;
bool isActive = true;
char grade = 'A';
string name = "Amina";
var city = "Karachi";

Console.WriteLine("=== 1. Data Types & Variables ===");
Console.WriteLine($"Name: {name}, City: {city}, Age: {age}, Grade: {grade}");
Console.WriteLine($"Price: {price}, Balance: {balance:F2}, Active: {isActive}\n");

// ==========================================
// 2. CONDITIONS (if/else & switch)
// ==========================================
Console.WriteLine("=== 2. Conditions ===");
int score = 84;

if (score >= 90)
{
    Console.WriteLine("Score Check: Grade A");
}
else if (score >= 75)
{
    Console.WriteLine("Score Check: Grade B");
}
else
{
    Console.WriteLine("Score Check: Grade C or below");
}

string day = "Wednesday";
string dayType = day switch
{
    "Saturday" or "Sunday" => "Weekend",
    _ => "Weekday"
};
Console.WriteLine($"Day Check ({day}): {dayType}\n");

// ==========================================
// 3. LOOPS (for, while, foreach)
// ==========================================
Console.WriteLine("=== 3. Loops ===");
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"for loop iteration: {i}");
}

int countdown = 3;
while (countdown > 0)
{
    Console.WriteLine($"while countdown: {countdown}");
    countdown--;
}

string[] tools = { "dotnet", "git", "sql" };
foreach (string tool in tools)
{
    Console.WriteLine($"foreach tool: {tool}");
}
Console.WriteLine();

// ==========================================
// 4. FIVE EXERCISES (WITH SOLUTIONS)
// ==========================================
Console.WriteLine("=== 4. Five Exercises ===");

// Exercise 1: Profile & Budget Summary
string itemName = "Notebook";
int quantity = 3;
decimal unitPrice = 250.00m;
bool taxApplies = true;
decimal subtotal = quantity * unitPrice;
decimal total = taxApplies ? subtotal * 1.05m : subtotal;
Console.WriteLine($"Ex 1 -> {quantity} x {itemName} = {total:F2}");

// Exercise 2: Even or Odd Checker
int number = 17;
string evenOrOdd = (number % 2 == 0) ? "Even" : "Odd";
Console.WriteLine($"Ex 2 -> {number} is {evenOrOdd}");

// Exercise 3: Ticket Pricing by Age
int ticketAge = 28;
string ticketPrice;
if (ticketAge < 5)
{
    ticketPrice = "Free";
}
else if (ticketAge <= 12)
{
    ticketPrice = "Child ($5)";
}
else if (ticketAge <= 59)
{
    ticketPrice = "Standard ($12)";
}
else
{
    ticketPrice = "Senior ($8)";
}
Console.WriteLine($"Ex 3 -> Age {ticketAge}: {ticketPrice}");

// Exercise 4: Sum of First N Numbers
int n = 10;
int sum = 0;
for (int i = 1; i <= n; i++)
{
    sum += i;
}
Console.WriteLine($"Ex 4 -> Sum from 1 to {n}: {sum}");

// Exercise 5: FizzBuzz Up to 30
Console.WriteLine("Ex 5 -> FizzBuzz (1 to 30):");
for (int i = 1; i <= 30; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.Write("FizzBuzz ");
    }
    else if (i % 3 == 0)
    {
        Console.Write("Fizz ");
    }
    else if (i % 5 == 0)
    {
        Console.Write("Buzz ");
    }
    else
    {
        Console.Write($"{i} ");
    }
}
Console.WriteLine();