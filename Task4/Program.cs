using System;
using System.Text;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.Write("Введіть текст: ");
            string text = Console.ReadLine();

            char[] chars = text.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                int pos = i + 1;

                if (pos % 15 == 0)
                {
                    chars[i] = '?';
                }
                else if (pos % 3 == 0)
                {
                    chars[i] = 'X';
                }
                else if (pos % 5 == 0)
                {
                    chars[i] = '9';
                }
            }

            string result = new string(chars);
            Console.WriteLine("Результат: " + result);
        }
    }
}