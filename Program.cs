using LINQBasicDemo;
using System;
using System.Diagnostics.CodeAnalysis;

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


        // Case 1
        User user1 = new User(1, 10, "User 1", "ADMIN", "ACTIVE");
        User user2 = new User(2, 15, "User 2", "GUEST", "INACTIVE");
        User user3 = new User(3, 17, "User 3", "USER", "ACTIVE");
        User user4 = new User(4, 26, "User 4", "USER", "ACTIVE");
        User user5 = new User(5, 4, "User 5", "GUEST", "INACTIVE");
        User user6 = new User(6, 30, "User 6", "USER", "INACTIVE");
        User user7 = new User(7, 35, "User 7", "GUEST", "ACTIVE");
        User user8 = new User(8, 33, "User 8", "GUEST", "ACTIVE");
        List<User> users = new List<User> { user1, user2, user3, user4, user5, user6, user7, user8 };

        // Task 1 - Filter Active User
        Console.WriteLine("\n========== Task 1 ==========");
        var activeUsers = users.Where(x => x.IsActive).ToList();
        var matureActiveUsers = activeUsers.Where(user => user.Age >= 18);
        foreach ( var user in matureActiveUsers )
        {
            Console.WriteLine($"{user.Name} - {user.Role} - {user.Age}");
        }

        // Task 2 - Statistik Role
        Console.WriteLine("\n========== Task 2 ==========");
        var roles = new List<string> { "ADMIN", "USER", "GUEST" };
        var getStatistikRole = (string role) =>
        {
            var newRole = role.ToUpper();
            if (!roles.Contains(newRole)) throw new ArgumentException("Role Invalid!");
            var sum = users.Where((user) => user.Role == newRole).Count();

            return newRole + ": " + sum;
        };

        Console.WriteLine(getStatistikRole("admin"));
        Console.WriteLine(getStatistikRole("user"));
        Console.WriteLine(getStatistikRole("guest"));

        // Task 3 - Oldest Active User
        Console.WriteLine("\n========== Task 3 ==========");
        var oldestActiveUser = activeUsers.MaxBy(u => u.Age);
        Console.WriteLine($"Oldest active user: {oldestActiveUser?.Name} ({oldestActiveUser?.Age})");

        // Task 4 - Mapping ( Transform )
        Console.WriteLine("\n========== Task 4 ==========");
        var activeUsersMapped = activeUsers.Select(x => $"{x.Name} ({x.Role})");
        foreach(var user in activeUsersMapped )
        {
            Console.WriteLine(user);
        }

    }
}

