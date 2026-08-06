using System;

// Interface
interface IPayable
{
    double CalculatePay();
}

// Base Class
class Person
{
    protected string Name;

    public Person(string name)
    {
        Name = name;
    }

    public void DisplayPerson()
    {
        Console.WriteLine("Name : " + Name);
    }
}

// Derived Class - HourlyEmployee
class HourlyEmployee : Person, IPayable
{
    public double HoursWorked { get; set; }
    public double PayPerHour { get; set; }

    public HourlyEmployee(string name, double hoursWorked, double payPerHour)
        : base(name)
    {
        HoursWorked = hoursWorked;
        PayPerHour = payPerHour;
    }

    // Implement Interface Method
    public double CalculatePay()
    {
        return HoursWorked * PayPerHour;
    }

    public void Display()
    {
        DisplayPerson();
        Console.WriteLine("Hours Worked : " + HoursWorked);
        Console.WriteLine("Pay Per Hour : " + PayPerHour);
        Console.WriteLine("Total Pay : " + CalculatePay());
    }
}

// Derived Class - PermanentEmployee
class PermanentEmployee : Person, IPayable
{
    public double HRA { get; set; }
    public double DA { get; set; }
    public double Tax { get; set; }
    public double NetPay { get; set; }

    public PermanentEmployee(string name, double netPay, double hra, double da, double tax)
        : base(name)
    {
        NetPay = netPay;
        HRA = hra;
        DA = da;
        Tax = tax;
    }

    // Implement Interface Method
    public double CalculatePay()
    {
        return NetPay + HRA + DA - Tax;
    }

    public void Display()
    {
        DisplayPerson();
        Console.WriteLine("Net Pay : " + NetPay);
        Console.WriteLine("HRA : " + HRA);
        Console.WriteLine("DA : " + DA);
        Console.WriteLine("Tax : " + Tax);
        Console.WriteLine("Total Pay : " + CalculatePay());
    }
}

// Main Class
class Program
{
    static void Main(string[] args)
    {
        HourlyEmployee h = new HourlyEmployee("John", 40, 250);

        PermanentEmployee p = new PermanentEmployee("Moses", 30000, 5000, 3000, 2000);

        Console.WriteLine("Hourly Employee");
        h.Display();

        Console.WriteLine();

        Console.WriteLine("Permanent Employee");
        p.Display();

        Console.ReadLine();
    }
}