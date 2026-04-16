using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_25._04
{
    class Ladder
    {
        static void Main1()
        {
            Console.WriteLine("=== Задание 3: Вывод чисел от A до B ===");

            Console.Write("Введите A: ");
            int A = int.Parse(Console.ReadLine());

            Console.Write("Введите B (A < B): ");
            int B = int.Parse(Console.ReadLine());

            if (A >= B || A <= 0 || B <= 0)
            {
                Console.WriteLine("Ошибка: A и B должны быть положительными целыми, A < B!");
                return;
            }

            for (int i = A; i <= B; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i);
                    if (j < i) Console.Write(" ");
                }
                Console.WriteLine(); 
            }
        }
    }
}