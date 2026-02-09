using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp;

public class Calculator
{
    private const string ResultFormat = "F4";

    public void Run()
    {
        while (true)
        {
            try
            {
                // Ввод данных
                if (!TryGetNumber("Введите первое число: ", out double a)) continue;
                if (!TryGetOperation(out char operation)) continue;
                if (!TryGetNumber("Введите второе число: ", out double b)) continue;

                // Вычисление
                if (!TryCalculate(a, operation, b, out double result)) continue;

                // Вывод результата
                Console.WriteLine($"Результат: {result.ToString(ResultFormat)}");

                // Запрос продолжения
                Console.Write("Повторить? (y/n): ");
                if (Console.ReadLine()?.ToLower() != "y") break;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Критическая ошибка: {ex.Message}");
            }
        }
    }

    private bool TryGetNumber(string prompt, out double value)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Ошибка: ввод не может быть пустым");
            value = 0;
            return false;
        }

        if (!double.TryParse(input, out value))
        {
            Console.WriteLine("Ошибка: введите корректное число");
            return false;
        }

        return true;
    }

    private bool TryGetOperation(out char operation)
    {
        Console.Write("Введите операцию (+, -, *, /): ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input) || input.Length == 0)
        {
            Console.WriteLine("Ошибка: введите операцию");
            operation = '\0';
            return false;
        }

        operation = input[0];

        if (operation != '+' && operation != '-' && operation != '*' && operation != '/')
        {
            Console.WriteLine("Ошибка: неизвестная операция");
            return false;
        }

        return true;
    }

    private bool TryCalculate(double a, char operation, double b, out double result)
    {
        result = 0;

        // Проверка деления на ноль
        if (operation == '/' && b == 0)
        {
            Console.WriteLine("Ошибка: деление на ноль");
            return false;
        }

        // Выполнение операции
        switch (operation)
        {
            case '+':
                result = a + b;
                break;
            case '-':
                result = a - b;
                break;
            case '*':
                result = a * b;
                break;
            case '/':
                result = a / b;
                break;
            default:
                Console.WriteLine($"Ошибка: неизвестная операция '{operation}'");
                return false;
        }

        // Проверка переполнения
        if (double.IsInfinity(result))
        {
            Console.WriteLine("Ошибка: результат превысил допустимый диапазон");
            return false;
        }

        if (double.IsNaN(result))
        {
            Console.WriteLine("Ошибка: результат не является числом");
            return false;
        }

        return true;
    }
}

