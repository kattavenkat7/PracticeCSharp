using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace Practice.CSharp;

public class Operators
{
    // Arithmetic Operators
    public int Add(int a, int b) =>a + b;
    public int Subtract(int a, int b) => a - b;
    public int Multiply(int a, int b) => a * b;
    public double Divide(int a, int b) => b != 0 ? (double)a / b : throw new DivideByZeroException();
   
   //Comparison Operators
    public bool IsEqual(int a, int b) => a == b;
    public bool IsNotEqual(int a, int b) => a != b;
    public bool IsGreaterThan(int a, int b) => a > b;
    public bool IsLessThan(int a, int b) => a < b;
    public bool IsGreaterThanOrEqual(int a, int b) => a >= b;
    public bool IsLessThanOrEqual(int a, int b) => a <= b;

    //Logical Operators
    public bool And(bool a, bool b) => a && b;
    public bool Or(bool a, bool b) => a || b;
    public bool Not(bool a) => !a;

    // Assignment Operators
    public int Assign(ref int a, int value) => a = value;

    // Increment and Decrement Operators
    public int Increment(ref int a) => ++a;
    public int Decrement(ref int a) => --a;

    // Ternary Operator
    public int Ternary(bool condition, int trueValue, int falseValue) => condition ? trueValue :  falseValue;

    // Null-Coalescing Operator
    public string NullCoalescing(string input) => input ?? "Default Value";

}
