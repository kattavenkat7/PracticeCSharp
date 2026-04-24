using System;
using System.IO.Compression;
using Microsoft.VisualBasic;

namespace Practice.CSharp;

public class PersonOne
{
    //Methods
    public void Speak()
    {
        Console.WriteLine("Hello, I am a person.");
    }

    //Return type method
    public string GetName()
    {
        return "John Doe";
    }

    //Method with parameters
    public List<string> GetFavoriteFoods(List<string> foods, bool breakfast = false)
    {
        if (breakfast)
        {
            foods.Add("Pancakes");
            foods.Add("Waffles");
        }
        else
        {
            foods.Add("Pizza");
            foods.Add("Burger");
            foods.Add("Pasta");
        }
        return foods;
    }


    //public List<string> GetFavoriteFoods(List<string> foods, bool breakfast = false)=> breakfast ? foods.Concat(new List<string> { "Pancakes", "Waffles" }).ToList() : foods.Concat(new List<string> { "Pizza", "Burger", "Pasta" }).ToList();

    //ref method
    //ref main purpose is to allow a method to modify the value of a variable passed to it
    public void UpdateName(ref string name)
    {
        name = "Jane Doe";
    }

    //in/out
    //in main purpose is to allow a method to return a value through its parameters
    public void UpdateNameOut(out string name)
    {
        name = "Jane Doe";
    }

    //in main purpose is to allow a method to read the value of a variable passed to it without modifying it
    public void UpdateNameIn(in string name)
    {
        Console.WriteLine(name);
    }
}

public static class PersonExtensions
{
    public static void MethodCall()
    {
        var person = new PersonOne();
        
        var foods = new List<string>();
        foods = person.GetFavoriteFoods(foods, false);
        Console.WriteLine("Favorite Foods:");
        foreach (var food in foods)
        {
            Console.WriteLine(food);
        }

        //ref method call
        string name = "John Doe";
        person.UpdateName(ref name);
        Console.WriteLine(name);
        //out method call
        person.UpdateNameOut(out string outName);
        Console.WriteLine(outName);
    }
}
