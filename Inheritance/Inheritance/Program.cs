using System;

interface IPayable
{
    double CalculatePay();
}

class Person
{
    protected string Name;

    public Person(string name)
    {
        Name = name;
    }

    public void Display()
    {
        Console.WriteLine("Name : " + Name);
    }
}

class HourlyEmployee : Person, IPayable
{
    public double HoursWorked;
    public double PayPerHour;

    public HourlyEmployee(string name, double hoursWorked, double payPerHour)
        : base(name)
    {
        HoursWorked = hoursWorked;
        PayPerHour = payPerHour;
    }

    public double CalculatePay()
    {
        return HoursWorked * PayPerHour;
    }
}

class PermanentEmployee : Person, IPayable
{
    public double NetPay;
    public double HRA;
    public double DA;
    public double Tax;

    public PermanentEmployee(string name, double netPay,
                             double hra, double da, double tax)
        : base(name)
    {
        NetPay = netPay;
        HRA = hra;
        DA = da;
        Tax = tax;
    }

    public double CalculatePay()
    {
        return NetPay + HRA + DA - Tax;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Interface reference to HourlyEmployee
        IPayable h = new HourlyEmployee("Hari", 40, 250);

        // Interface reference to PermanentEmployee
        IPayable p = new PermanentEmployee("Ravi", 30000, 5000, 3000, 2000);

        Console.WriteLine("Hourly Employee Pay : " + h.CalculatePay());
        Console.WriteLine("Permanent Employee Pay : " + p.CalculatePay());
    }
}