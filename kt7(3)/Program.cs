using System;

public class Calculator
{
    public static double Add(double x, double y)
    {
        return x + y;
    }

    public static double Subtract(double x, double y)
    {
        return x - y;
    }

    public static double Multiply(double x, double y)
    {
        return x * y;
    }

    public static double Divide(double x, double y)
    {
        if (y == 0)
            throw new DivideByZeroException("Деление на ноль!");
        return x / y;
    }
}

class Program
{
    public static double Calculate(double x, double y, Func<double, double, double> operation)
    {
        return operation(x, y);
    }

    static void Main(string[] args)
    {
        double a = 10.5;
        double b = 2.5;

        Console.WriteLine($"a = {a}, b = {b}");

        Console.WriteLine("Базовые операции:");
        Console.WriteLine($"Сложение: {Calculate(a, b, Calculator.Add)}");
        Console.WriteLine($"Вычитание: {Calculate(a, b, Calculator.Subtract)}");
        Console.WriteLine($"Умножение: {Calculate(a, b, Calculator.Multiply)}");
        Console.WriteLine($"Деление: {Calculate(a, b, Calculator.Divide)}");

        Console.WriteLine("Контрвариантность:");
        Func<double, double, double> intOperation = (x, y) => ((int)x + (int)y) * 1.5;
        double result1 = Calculate(a, b, intOperation);
        Console.WriteLine($"Операция с int: {result1}");

        Func<double, double, double> objectOperation = (x, y) => x * x + y * y;
        double result2 = Calculate(a, b, objectOperation);
        Console.WriteLine($"Квадраты: {result2}");

        Console.WriteLine("Ковариантность:");
        Func<double, double, double> intResultOperation = (x, y) => (int)(x * y);
        double result3 = Calculate(a, b, intResultOperation);
        Console.WriteLine($"Умножение с int: {result3}");

        Console.WriteLine("Комбинация:");
        Func<double, double, double> intIntOperation = (x, y) => (int)x * (int)x + (int)y * (int)y;
        double result4 = Calculate(a, b, intIntOperation);
        Console.WriteLine($"Сумма квадратов int: {result4}");

        Console.WriteLine("Лямбда-выражения:");
        Func<double, double, double> maxOperation = (x, y) => Math.Max((int)x, (int)y);
        double result5 = Calculate(a, b, maxOperation);
        Console.WriteLine($"Math.Max: {result5}");

        Func<double, double, double> sqrtOperation = (x, y) => Math.Sqrt(x * x + y * y);
        double result6 = Calculate(a, b, sqrtOperation);
        Console.WriteLine($"Гипотенуза: {result6}");

        Console.WriteLine("Пользовательские операции:");
        Func<double, double, double> powerOperation = (x, y) => Math.Pow(x, y);
        Console.WriteLine($"Степень: {Calculate(a, b, powerOperation)}");

        Func<double, double, double> avgOperation = (x, y) => (x + y) / 2;
        Console.WriteLine($"Среднее: {Calculate(a, b, avgOperation)}");

        Func<double, double, double> customOperation = (x, y) => (x + y) * (x - y);
        Console.WriteLine($"(a+b)*(a-b): {Calculate(a, b, customOperation)}");
    }
}