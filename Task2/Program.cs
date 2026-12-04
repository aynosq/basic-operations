using System;
using System.Text;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;

            Console.Write("Введіть текст: ");
            string text = Console.ReadLine();

            Console.Write("Скільки перших слів видалити (X): ");
            int x = Convert.ToInt32(Console.ReadLine());

            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string result = "";
            for (int i = x; i < words.Length; i++)
            {
                result += words[i];
                if (i < words.Length - 1)
                {
                    result += " ";
                }
            }

            Console.WriteLine("Результат: " + result);
        }
    }
}