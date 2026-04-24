using System;
using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;

namespace Practice.CSharp;

/// <summary>
/// What is LINQ
/// LINQ (Language Integrated Query) is a feature in C# that allows you to query collections(LIST,DICTIONARY,ARRAY) of data in a consistent manner.
/// It provides a syntax similar to SQL for querying arrays, lists, XML, databases, and other data sources.

/// </summary>
public class Linq
{
    //Create a list of person with different ages and names for linq demonstration
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }

    }

    public static void GetAdults()
    {
        var people = new List<Person>
        {
            new Person { Name = "David", Age = 40 },
            new Person { Name = "Alice", Age = 25 },
            new Person { Name = "Bob", Age = 30 },
            new Person { Name = "XYZ", Age = 30 },
            new Person { Name = "Charlie", Age = 35 },
            new Person { Name = "Charlie", Age = 32 },
            new Person { Name = "Eve", Age = 28 }
        };
//(input)x=>(output)x>20
//SQL - select P.* from person AS P where P.age >=30;
        // Example LINQ query
        var adults = from P in people
                     where P.Age >= 30
                     orderby P.Name , P.Age 
                     select P;

                     var adults1 = people
                     .Where(r=>r.Age>=30)
                     .OrderBy(r=>r.Name)
                     .ThenBy(r=>r.Age)
                     .Skip(2)
                     .Select(r=> new Employee()
                     {
                         Name = r.Name,
                         Age = r.Age,
                         Department = "Unknown"
                     })
                     .ToList();

                     bool anybelowthirty = adults.All(r => r.Age > 30);
                     var containsCharlie = adults.Any(r => r.Name == "Charlie");
                     var nameagegroups = people.GroupBy(r=>r.Age).Select(g => new { Age = g.Key, People = g.ToList() });

         //ToLookUp vs contains



        foreach (var adult in adults)
        {
            Console.WriteLine($"{adult.Name} is {adult.Age} years old.");
        }
    }
}
