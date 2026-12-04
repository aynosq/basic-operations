using System;
using System.Text;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Площу якої фігури ви хочете отримати?");
            Console.WriteLine("1. Квадрат");
            Console.WriteLine("2. Круг");
            Console.WriteLine("3. Прямокутник");
            Console.WriteLine("4. Трикутник");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            double area = 0;

            if (choice == "1" || choice.ToLower() == "квадрат")
            {
                Console.Write("Введіть сторону квадрата: ");
                double side = Convert.ToDouble(Console.ReadLine().Replace('.', ','));
                area = side * side;
                Console.WriteLine("Площа квадрата = " + area);
            }
            else if (choice == "2" || choice.ToLower() == "круг")
            {
                Console.Write("Введіть радіус круга: ");
                double r = Convert.ToDouble(Console.ReadLine().Replace('.', ','));
                area = Math.PI * r * r;
                Console.WriteLine("Площа круга = " + area);
            }
            else if (choice == "3" || choice.ToLower() == "прямокутник")
            {
                Console.Write("Введіть першу сторону: ");
                double a = Convert.ToDouble(Console.ReadLine().Replace('.', ','));
                Console.Write("Введіть другу сторону: ");
                double b = Convert.ToDouble(Console.ReadLine().Replace('.', ','));
                area = a * b;
                Console.WriteLine("Площа прямокутника = " + area);
            }
            else if (choice == "4" || choice.ToLower() == "трикутник")
            {
                Console.Write("Введіть основу трикутника: ");
                double baseSide = Convert.ToDouble(Console.ReadLine().Replace('.', ','));
                Console.Write("Введіть висоту трикутника: ");
                double height = Convert.ToDouble(Console.ReadLine().Replace('.', ','));
                area = (baseSide * height) / 2;
                Console.WriteLine("Площа трикутника = " + area);
            }
            else
            {
                Console.WriteLine("Невідома фігура.");
            }
        }
    }
}