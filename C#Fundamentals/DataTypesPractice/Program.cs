using System;

class Program
{
    static void Main()
    {
        int marks = 75;

        if (marks >= 80)
            Console.WriteLine("A+");
        else if (marks >= 70)
            Console.WriteLine("A");
        else if (marks >= 60)
            Console.WriteLine("B");
        else
            Console.WriteLine("Fail");
    }
}