using System;

internal class Program
{
    static void Main(string[] args)
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
        Console.WriteLine("Original List " + string.Join(",", numbers));

        var evenNumbers = numbers.Where((n) => n % 2 == 0).ToList();
        Console.WriteLine("Even numbers: " + string.Join(",", evenNumbers));

        var squaredNumbers = numbers.Select((n) => n * n).ToList();
        Console.WriteLine(string.Join(",", squaredNumbers));

        var mixed = new List<object> { 1, "two", 3, 4, "five" };
        var intNumbers = mixed.OfType<int>().ToList();
        var stringNumbers = mixed.OfType<string>().ToList();
        Console.WriteLine("Int numbers: " +  string.Join(",", intNumbers));
        Console.WriteLine("String numbers: " + string.Join(",", stringNumbers));

        int sum = numbers.Sum();
        int count = numbers.Count();
        Double avg = numbers.Average();
        Console.WriteLine($"Sum: {sum}, Count: {count}, Average: {avg}");

        var sumEvenSquared = numbers
        .Where(n => n % 2 == 0)
        .Select(n => n * n)
        .Sum();

        Console.WriteLine("Sum of squares of even numbers: " + sumEvenSquared);

        // Practice

        // Practice 1 Filter & Transform
        List<int> tenNumbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        var squaredEvenNumbers = tenNumbers.Where((n) => n % 2 == 0).Select((n) => n * n);
        Console.WriteLine("\n( Practice 1 ) Squared Even Numbers: " + string.Join (",", squaredEvenNumbers));

        // Practice 2 Type & Loop
        List<object> mixedNumbers = new List<object> { 1, 2, "three", "four", "five", 6 };
        var realNumbers = mixedNumbers.OfType<int>();
        Console.WriteLine("\n( Practice 2 )");
        foreach( int number in realNumbers)
        {
            Console.WriteLine(number);
        }

        // Practice 3 Aggregate
        int sumTenNumbers = tenNumbers.Sum();
        int sumEvenTenNumbers = tenNumbers.Where((n) => n % 2 == 0).Sum();
        Double avgOddTenNumbers = tenNumbers.Where((n) => n%2 != 0).Average();
        Console.WriteLine("\n( Practice 3 )");
        Console.WriteLine($"sum 10 numbers: " + sumTenNumbers);
        Console.WriteLine($"sum even 10 numbers: " + sumEvenTenNumbers);
        Console.WriteLine($"avg odd 10 numbers: " + avgOddTenNumbers);
    }
}

