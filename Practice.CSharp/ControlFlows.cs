using System;

namespace Practice.CSharp;

public class ControlFlows
{
    // If-Else Statement
    public string CheckEvenOdd(int number)
    {
        if (number % 2 == 0)
        {
            return "Even";
        }
        else if (number % 2 != 0)
        {
            return "Odd";
        }
        else
        {
            return "Invalid number";
        }
    }

    // Switch Statement
    public string GetDayOfWeek(int dayNumber)
    {
        switch (dayNumber)
        {
            case 1:
                return "Monday";
            case 2:
                return "Tuesday";
            case 3:
                return "Wednesday";
            case 4:
                return "Thursday";
            case 5:
                return "Friday";
            case 6:
                return "Saturday";
            case 7:
                return "Sunday";
            default:
                return "Invalid day number";
        }
    }


    // For Loop
    public void PrintNumbers(int count)
    {
        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine(i);                   
        }
    }

//foreach loop
    public void PrintFoodList(List<string> foodList)
    {
        foreach (var food in foodList)
        {
            Console.WriteLine(food);
        }
    }

    //While Loop
    public void PrintNumbersWhile(int count)
    {
        int i = 1;
        while (i <= count)
        {
            Console.WriteLine(i);
            i++;
        }
    }

    //Do-While Loop
    public void PrintNumbersDoWhile(int count)
    {
        int i = 1;
        do
        {
            Console.WriteLine(i);
            i++;
        } while (i <= count);
    }

}
