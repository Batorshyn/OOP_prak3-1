using System;

class Program
{
    static float F(float x, float a, float b)
    {
        if (x < 0 && b < 0)
            return a * x + b;
        else if (x > -1 && x < 1 && a > 0)
            return a * x * x;
        else if (x > 0 && b < 0)
            return a * x - b;
        else
            return 0;
    }

    static double F(double x, double a, double b)
    {
        if (x < 0 && b < 0)
            return a * x + b;
        else if (x > -1 && x < 1 && a > 0)
            return a * x * x;
        else if (x > 0 && b < 0)
            return a * x - b;
        else
            return 0;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine());

        Console.Write("Введіть a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введіть b: ");
        double b = double.Parse(Console.ReadLine());

        double result = F(x, a, b);
        Console.WriteLine($"Результат (double): {result}");

        float resultFloat = F((float)x, (float)a, (float)b);
        Console.WriteLine($"Результат (float): {resultFloat}");
    }
}