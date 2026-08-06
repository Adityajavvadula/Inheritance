using System;


class Person
{
    protected string FirstName;
    protected string LastName;
    protected string Email;
    protected DateTime DateOfBirth;

    public Person(string firstName, string lastName, string email, DateTime dateOfBirth)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DateOfBirth = dateOfBirth;
    }

    public void DisplayPerson()
    {
        Console.WriteLine("Name : " + FirstName + " " + LastName);
        Console.WriteLine("Email : " + Email);
        Console.WriteLine("Date Of Birth : " + DateOfBirth.ToShortDateString());
    }
}
class HourlyEmployee : Person
{
    public double HoursWorked {  get; set; }
    public double PayPerHour {  get; set; }

    public HourlyEmployee(string firstName, string lastName, string email, DateTime dateOfBirth, double hoursWorked, double payPerHour) : base(firstName, lastName, email, dateOfBirth)
    {
        HoursWorked= hoursWorked;
        PayPerHour = payPerHour;
    }

    public void DiplayHourlyEmployee()
    {
        DisplayPerson();
        Console.WriteLine("Hours Worked : " + HoursWorked);
        Console.WriteLine(" Pay Per Hour : " + PayPerHour);
        Console.WriteLine("Salary : " + (HoursWorked *  PayPerHour));
    }
}


class PermanentEmployee : Person
{
    public double HRA { get; set;  }
    public double DA {  get; set; }
    public double Tax {  get; set; }
    public double NetPay { get; set; }
    public double TotalPay { get; set;  }

    public PermanentEmployee(string firstName, string lastName, string email, DateTime dateOfBirth, double netPay, double hra, double da, double tax): base(firstName, lastName , email, dateOfBirth)
    {
        NetPay = netPay;
        HRA = hra;
        DA = da;
        Tax = tax;
        TotalPay = NetPay + HRA + DA - Tax;
    }

    public void DisplayPermanentEmployee()
    {
        DisplayPerson();
        Console.WriteLine("Net Pay : " + NetPay);
        Console.WriteLine("HRA : " + HRA);
        Console.WriteLine("DA : " + DA);
        Console.WriteLine("Tax : " + Tax);
        Console.WriteLine("Total Pay : " + TotalPay);
    }
}

class Program
{
    static void Main(string[] args)
    {
        HourlyEmployee h = new HourlyEmployee("John", "Moses", " johnmoses2410@gmail.com", new DateTime(2005, 10, 24), 68, 780);
        Console.WriteLine(" ----- Hourly Employee ----- ");
        h.DiplayHourlyEmployee();

        Console.WriteLine();

        PermanentEmployee p = new PermanentEmployee("David", "Bon", "davidbon@gmail.com", new DateTime(1988, 10, 15), 30000, 5000, 3000, 2000);

        Console.WriteLine(" ----- Permanent Employee ----- ");
        p.DisplayPermanentEmployee();
    }
}
