using System;

namespace MyApp
{
    internal class Program
    {
        delegate int MyDelegate(int[] arr);

        static MyDelegate func = (arr) =>
        {
            int count = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 7 == 0)
                    count++;
            }
            return count;
        };
        static void Main(string[] args)
        {
            int[] numbers = { 7, 3, 14, 20, 21, 5 };
            Console.WriteLine("Result: " + func(numbers));
        }
    }
}