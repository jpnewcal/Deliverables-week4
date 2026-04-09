using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 10, 15, 20, 25, 30 };

        Console.WriteLine("Number Check:\n");

        for (int i = 0; i < numbers.Length; i++)
        {
            int num = numbers[i];

            if (num > 20)
            {
                Console.WriteLine(num + " is greater than 20");
            }
            else
            {
                Console.WriteLine(num + " is less than 20");
            }
        }

    }
}