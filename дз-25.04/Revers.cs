using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_25._04
{
    class Revers
    {
        static void Main1()
        {
            Console.WriteLine("=== Задание 4: Переворот числа ===");

            Console.Write("Введите целое число N (> 0): ");
            string input = Console.ReadLine();

            if (!long.TryParse(input, out long N) || N <= 0)
            {
                Console.WriteLine("Ошибка: введите положительное целое число!");
                return;
            }

            
            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            string reversed = new string(chars);

            
            long result = long.Parse(reversed);

            Console.WriteLine($"Число, полученное при прочтении справа налево: {result}");
        }
    }
}
