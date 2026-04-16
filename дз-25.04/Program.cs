namespace дз_25._04
{
    class Program
    {
        static void Main1()
        {
            Console.WriteLine("=== Задание 1: Квадраты на прямоугольнике ===");

            Console.Write("Введите A (длина прямоугольника): ");
            int A = int.Parse(Console.ReadLine());

            Console.Write("Введите B (ширина прямоугольника): ");
            int B = int.Parse(Console.ReadLine());

            Console.Write("Введите C (сторона квадрата): ");
            int C = int.Parse(Console.ReadLine());

            if (A <= 0 || B <= 0 || C <= 0)
            {
                Console.WriteLine("Ошибка: все значения должны быть положительными целыми числами!");
                return;
            }

            if (C > A || C > B)
            {
                Console.WriteLine("В прямоугольнике нельзя разместить ни одного квадрата со стороной C.");
                Console.WriteLine($"Количество квадратов: 0");
                Console.WriteLine($"Площадь незанятой части: {A * B}");
                return;
            }

            int kolPoDline = A / C;
            int kolPoShrine = B / C;
            int kolichestvoKvadratov = kolPoDline * kolPoShrine;

            long ploshadRect = (long)A * B;
            long ploshadKvadratov = (long)kolichestvoKvadratov * C * C;
            long nezanyatayaPloshad = ploshadRect - ploshadKvadratov;

            Console.WriteLine($"Количество размещенных квадратов: {kolichestvoKvadratov}");
            Console.WriteLine($"Площадь незанятой части прямоугольника: {nezanyatayaPloshad}");
        }
    }
}
