using System;

class Program
{
    static long FibonacciIterative(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        if (n == 0) return 0;
        if (n == 1) return 1;

        long prev = 0;
        long curr = 1;
        for (int i = 2; i <= n; i++)
        {
            long next = prev + curr;
            prev = curr;
            curr = next;
        }
        return curr;
    }

    static long FibonacciRecursive(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        if (n == 0) return 0;
        if (n == 1) return 1;
        return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
    }

    static void Main(string[] args)
    {
        Console.WriteLine("C# Fibonacci Examples — iterative and recursive");
        Console.WriteLine("Enter a non-negative integer (n): ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
        {
            Console.WriteLine("Please enter a valid non-negative integer.");
            return;
        }

        Console.WriteLine($"Iterative: Fibonacci({n}) = {FibonacciIterative(n)}");

        if (n <= 40) // avoid very slow recursion for large n
        {
            Console.WriteLine($"Recursive: Fibonacci({n}) = {FibonacciRecursive(n)}");
        }
        else
        {
            Console.WriteLine("Recursive result skipped for n > 40 (performance reasons). Try the iterative version.");
        }

        // Optional: print first n numbers
        Console.Write("First {0} Fibonacci numbers: ", n);
        for (int i = 0; i <= n; i++)
        {
            Console.Write(FibonacciIterative(i));
            if (i < n) Console.Write(", ");
        }
        Console.WriteLine();
    }
}
