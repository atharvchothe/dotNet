using System;

class Program
{
    // Step 1: Declare a delegate
    public delegate int MathOperation(int a, int b);

    static void Main(string[] args)
    {
        Console.WriteLine("Demonstration of Delegates and Lambda Expressions in C#");
        Console.WriteLine("-------------------------------------------");

        // Step 2: Using Delegate with Normal Method
        MathOperation addDelegate = Add;
        int result1 = addDelegate(10, 5);
        Console.WriteLine("Addition using Delegate Method: " + result1);

        // Step 3: Using Anonymous Method
        MathOperation multiplyDelegate = delegate (int a, int b)
        {
            return a * b;
        };
        int result2 = multiplyDelegate(10, 5);
        Console.WriteLine("Multiplication using Anonymous Method: " + result2);

        // Step 4: Using Lambda Expression
        MathOperation subtractDelegate = (a, b) => a - b;
        int result3 = subtractDelegate(10, 5);
        Console.WriteLine("Subtraction using Lambda Expression: " + result3);

        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("Program Executed Successfully");
    }

    // Method for Delegate
    public static int Add(int x, int y)
    {
        return x + y;
    }
}