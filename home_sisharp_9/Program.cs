using System;

class Calculator
{
    public double Add(double a, double b)
    {
        return a + b;
    }

    public double Sub(double a, double b)
    {
        return a - b;
    }

    public double Mul(double a, double b)
    {
        return a * b;
    }

    public double Div(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Ділення на нуль заборонено!");

        return a / b;
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        try
        {
            Console.Write("Введіть перше число: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введіть друге число: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Виберіть операцію (+, -, *, /): ");
            string op = Console.ReadLine();

            double result;

            switch (op)
            {
                case "+":
                    result = calc.Add(a, b);
                    break;
                case "-":
                    result = calc.Sub(a, b);
                    break;
                case "*":
                    result = calc.Mul(a, b);
                    break;
                case "/":
                    result = calc.Div(a, b);
                    break;
                default:
                    throw new Exception("Невідома операція!");
            }

            Console.WriteLine("Результат: " + result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Помилка: введено не число!");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }
}
