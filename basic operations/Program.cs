using System;
using System.Text;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.Write("Введіть ціле число: ");
            long number = Convert.ToInt64(Console.ReadLine());

            long sign = 1;
            if (number < 0)
            {
                sign = -1;
                number = -number;
            }

            long reversed = 0;
            while (number > 0)
            {
                long digit = number % 10;
                reversed = reversed * 10 + digit;
                number = number / 10;
            }

            reversed = reversed * sign;
            Console.WriteLine("Результат: " + reversed);
        }
    }
}