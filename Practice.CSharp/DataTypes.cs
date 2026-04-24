using System;

namespace Practice.CSharp;

public class DataTypes
{
    // Value types
    public short ShortValue { get; set; } = 100;
    public int?IntegerValue { get; set; } = -10; //Primary keys, referencevalues, numofdaysworked, age, etc
    public long LongValue { get; set; } = 100000L; //Large numbers, IDs, etc
    public double DoubleValue { get; set; } = 3.14; //Decimal numbers, measurements, currancy, conversions etc
    public bool BooleanValue { get; set; } = true; //True/False values
    public char CharValue { get; set; } = 'A'; //Single characters

    // Reference types
    public object ObjectValue { get; set; } = new object();
    public DateTime? DateTimeValue { get; set; } = DateTime.Now;
    public string StringValue { get; set; } = "Hello, World!";

    //Arrays and Collections
    //Arrays are fixed size, Collections are dynamic size
    public int[] MarksArray { get; set; } = new int[] { 100, 90, 3, 4, 5 };
    public string[] FoodArray { get; set; } = new string[] { "Alice", "Bob", "Charlie" };
    //List is a dynamic array, it can grow and shrink in size
    //List is a generic collection, it can hold any type of data
    //List is a reference type, it is stored in the heap
    //List is a class, it has methods and properties
    //usage: List<string> foodList = new List<string> { "Pizza", "Burger", "Pasta" };
    public List<string> FoodList { get; set; } = new List<string> { "Pizza", "Burger", "Pasta" };

//Dictionary is a collection of key-value pairs, it is stored in the heap
    public Dictionary<int, string> StudentDictionary { get; set; } = new Dictionary<int, string>
    {
        { 1, "Alice" },
        { 2, "Bob" },
        { 3, "Charlie" }
    };

}

public class Person
{

    //properties
    public string Name { get; set; } = "John Doe";
    public int Age { get; set; }

    //Constructor
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
        //Logic before object creation
    }

    //Methods
    public void Speak()
    {
        Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old.");
    }

}

//class vs struct vs record
public record PersonRecord(string Name, int Age);
public class PersonDto
{
    public string Name { get; set; }
    public int Age { get; set; }
}

public enum DaysOfWeek
{
    Sunday = 100,
    Monday = 101,
    Tuesday = 102,
    Wednesday = 103,
    Thursday = 104,
    Friday = 105,
    Saturday = 106
}

public enum PassOptions
{
    Pass = 1,
    Fail = 0
}

//public const string ApiFailure="API call failed. Please try again later.";
