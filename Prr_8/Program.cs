using System;

namespace RowSum
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите n: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Введите epsilon: ");
            double eps = double.Parse(Console.ReadLine());

            double a = 1.5; // a(1) = 3^1 * 1! / 2! = 3/2
            double sum = 0;
            int i = 1;

            while (i <= n)
            {
                if (i > 1)
                {
                    // рекуррентная формула: a(i) = a(i-1) * 3*i / ((2i-1)*(2i))
                    a = a * 3 * i / ((2.0 * i - 1) * (2.0 * i));
                }

                Console.WriteLine($"a({i}) = {a:F6}");

                if (Math.Abs(a) >= eps)
                {
                    sum += a;
                }

                i++;
            }

            Console.WriteLine($"Сумма = {sum:F6}");
        }
    }
}