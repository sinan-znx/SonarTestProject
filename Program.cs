// SonarTestProject: Example code for SonarQube Scanner testing.
// Updated: Added 'Min' function to DataProcessor and more output to Main.

using System;
using System.Collections.Generic;
using System.Linq;

namespace SonarTestProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SonarQube Scanner Test Project");

            var calculator = new Calculator();
            Console.WriteLine($"Add: {calculator.Add(5, 3)}");
            Console.WriteLine($"Subtract: {calculator.Subtract(10, 4)}");
            Console.WriteLine($"Multiply: {calculator.Multiply(6, 7)}");
            Console.WriteLine($"Divide: {calculator.Divide(20, 4)}");

            var dataProcessor = new DataProcessor();
            var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine($"Sum: {dataProcessor.GetSum(numbers)}");
            Console.WriteLine($"Average: {dataProcessor.GetAverage(numbers)}");
            Console.WriteLine($"Max: {dataProcessor.GetMax(numbers)}");
            Console.WriteLine($"Min: {dataProcessor.GetMin(numbers)}"); // Added line
        }
    }

    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Subtract(int a, int b)
        {
            return a - b;
        }

        public int Multiply(int a, int b)
        {
            return a * b;
        }

        public double Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero");
            return (double)a / b;
        }
    }

    public class DataProcessor
    {
        public int GetSum(List<int> numbers)
        {
            return numbers.Sum();
        }

        public double GetAverage(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                return 0;
            return numbers.Average();
        }

        public int GetMax(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                throw new InvalidOperationException("List is empty");
            return numbers.Max();
        }

        public int GetMin(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                throw new InvalidOperationException("List is empty");
            return numbers.Min();
        }
    }
}
