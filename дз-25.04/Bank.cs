using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_25._04
{
    class Bank
    {
        static void Main()
        {
            Console.WriteLine("=== Задание 2: Рост банковского вклада ===");

            double S = 10000.0;
            Console.Write("Введите P (процент в месяц, 0 < P < 25): ");
            double P = double.Parse(Console.ReadLine());

            if (P <= 0 || P >= 25)
            {
                Console.WriteLine("Ошибка: P должно быть в диапазоне (0; 25)!");
                return;
            }

            int K = 0;

            while (S <= 11000)
            {
                S = S * (1 + P / 100);
                K++;
            }

            Console.WriteLine($"Через {K} месяцев вклад превысит 11000 руб.");
            Console.WriteLine($"Итоговый размер вклада S = {S:F2} руб.");
        }
    }
}
