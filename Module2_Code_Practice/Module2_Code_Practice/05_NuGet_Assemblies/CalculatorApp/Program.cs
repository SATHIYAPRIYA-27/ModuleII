using System;
using CalculatorLibrary;

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        Console.WriteLine("Addition: " + calc.Add(10, 20));
        Console.WriteLine("Multiplication: " + calc.Multiply(5, 4));
    }
}
