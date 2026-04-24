using System;
using System.Text;

namespace Practice.CSharp;

public class StringMethods
{
    Person person = new Person("John Doe", 20);

    public interface IPerson
    {
        string Name { get; set; }
        int Age { get; set; }

    }
public class Manager : Employee
    {
        protected Manager() : base('M')
        {
            
        }

        public new void DoWork() => Console.WriteLine($"{Name} is managing work.");

    }
 public class Employee() : IPerson
    {
        protected Employee(char staffType) : this()
        {
            StaffType = staffType;
        
        }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }

        public DateTime DateOfJoining { get; set; }

        public decimal Salary { get; set; }
        public char StaffType { get; set; }

        public virtual void DoWork() => Console.WriteLine($"{Name} is doing work.");

    }

    class Customer : IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string OrderName { get; set; }
    }


public static void Method(IPerson person)
    {
        if(person is Employee employee)
        {
            Console.WriteLine($"Employee Name: {employee.Name}, Age: {employee.Age}, Date Of Joining: {employee.DateOfJoining}, Salary: {employee.Salary}");
            Console.WriteLine("Person object is an Employee.");
        }
        else{
            var customer = person as Customer;
            Console.WriteLine($"Customer Name: {customer?.Name}, Age: {customer?.Age}, Order Name: {customer?.OrderName}");
            Console.WriteLine("Person object is a Customer.");
        }
    }

    //John Doe age is 20
    public void PrintPersonInfo()
    {
       // var x = "something";
       Console.WriteLine(string.Format("{0} age is {1}", person.Name, person.Age));
        Console.WriteLine($"{person.Name} age is {person.Age}");
    }


public const string Template = "{0} age is {1}";
    public string GetPersonInfo()
    {
        try
        {
            StringBuilder sb = new StringBuilder(Template);
            sb.Replace("{0}", person.Name);
            sb.Replace("{1}", person.Age.ToString());
            return sb.ToString();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return string.Empty;
        }
        finally
        {
            Console.WriteLine("Execution of GetPersonInfo completed.");
            //db connection cleanup
        }
       

    }
}

public class CustomException : Exception
{
    public long SessionId { get; set; }
    public string CaseNumber{get; set; }
    public Guid ErrorGuid { get; set; }
    public CustomException(string message, long sessionId) : base(message)
    {
        SessionId = sessionId;
        ErrorGuid = Guid.NewGuid();
        //guid format
        //ABX5-SDSD-2SDSDS-XXXX
    }
}

//Method overloading vs Method overriding
//Method overloading - defining multiple methods with the same name but different parameters.
//Method overriding - providing a new implementation for a method inherited from a base class.

//polymorphism - the ability of a variable, function or object to take on multiple forms. In this example, Employee and Customer both implement IPerson, allowing Method to handle different types of persons.
