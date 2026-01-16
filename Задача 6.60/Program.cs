
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        int m1 = 0, m2 = 0;
        int t = n;

        while (t > 0)
        {
            int d = t % 10;
            if (d > m1)
            {
                m2 = m1;
                m1 = d;
            }
            else if (d > m2 && d < m1)
            {
                m2 = d;
            }
            t /= 10;
        }
        Console.WriteLine($"{m1} and {m2}");
    }
}