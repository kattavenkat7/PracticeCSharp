using System;
using System.Reflection.Metadata.Ecma335;

namespace Practice.CSharp;

/// <summary>
/// What is polymorphism
/// Polymorphism is the ability of an object to take on many forms. 
/// It allows objects of different types to be treated as objects of a common super type.
/// What is Method overloading
/// Method overloading is a feature that allows a class to have more than one method with the same name, 
/// but with different parameters.
/// Compile time vs run time 
/// Compile-time polymorphism (also known as static polymorphism) is achieved through method overloading and operator overloading.
/// Run-time polymorphism (also known as dynamic polymorphism) is achieved through method overriding.
/// </summary>
public class Polymorphism
{
    //Methoid Overloading
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    //Shape area calculation using polymorphism
    //Give me example code below

    public interface IShape
    {
        decimal CalculateArea();
    }

    public class Circle : IShape
    {
        public  decimal Radius { get; set; }

        public Circle(decimal radius)
        {
            Radius = radius;
        }

        public decimal CalculateArea()
        {
            return (decimal)(Math.PI * (double)Radius * (double)Radius);
        }
    }

    public class Square : Rectangle
    {
        public Square(decimal side) : base(side, side)
        {
        }

        public override decimal CalculateArea()
        {
            return Length * Length;
        }


    }

    public class Rectangle : IShape
    {
        public decimal Length { get; set; }
        public decimal Width { get; set; }

        public Rectangle(decimal length, decimal width)
        {
            Length = length;
            Width = width;
        }

        public virtual decimal CalculateArea()
        {
            return Length * Width;
        }
    }

        public class Triangle : IShape
        {
            public decimal Base { get; set; }
            public decimal Height { get; set; }

            public Triangle(decimal baseLength, decimal height)
            {
                Base = baseLength;
                Height = height;
            }

            public decimal CalculateArea()
            {
                return (Base * Height) / 2;
            }
        }

        public static void GetAreas()
        {
            IShape circle = new Circle(5);
            IShape rectangle = new Rectangle(4, 6);
            IShape triangle = new Triangle(3, 4);

            Console.WriteLine($"Circle Area: {circle.CalculateArea():F2}");
            Console.WriteLine($"Rectangle Area: {rectangle.CalculateArea():F2}");
            Console.WriteLine($"Triangle Area: {triangle.CalculateArea():F2}");
        }


}

