//#1
while (true)
{
    try
    {
        Console.Write("Введите первое число: ");
        double number1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите второе число: ");
        double number2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите операцию (+, -, *, /, ^), иначе выход ('exit'): ");
        string op = Console.ReadLine().ToLower();
        double result1 = 0;
        if (op == "exit")
        {
            break;
        }
        switch (op)
        {
            case "+":
                static double Add(double number1, double number2) { return number1 + number2; }
                result1 = Add(number1, number2);
                break;
            case "-":
                static double Subtract(double number1, double number2) { return number1 - number2; }
                result1 = Subtract(number1, number2);
                break;
            case "*":
                static double Multiply(double number1, double number2) { return number1 * number2; }
                result1 = Multiply(number1, number2);
                break;
            case "/":
                if (number2 == 0)
                    throw new DivideByZeroException("Нельзя делить на ноль!");
                static double Division(double number1, double number2) { return number1 / number2; }
                result1 = Division(number1, number2);
                break;
            case "^":
                static double Exponentiation(double number1, double number2) { return Math.Pow(number1, number2); }
                result1 = Exponentiation(number1, number2);
                break;
            default: Console.WriteLine("Неизвестная операция!"); break;
        }
        if (op == "+" || op == "-" || op == "*" || op == "/" || op == "^")
        {
            Console.WriteLine($"Результат: {result1}");
        }
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }

    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Работа калькулятора завершена.");
    }
}
Console.WriteLine();
//#3
Console.Write("Введите делимое: ");
double n1 = Convert.ToDouble(Console.ReadLine());
double n2;
while (true)
{
    Console.Write("Введите делитель: ");
    n2 = Convert.ToDouble(Console.ReadLine());
    if (n2 != 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя:");
    }
}
double result = n1 / n2;
Console.WriteLine($"Результат деления {n1} на {n2} равен {result}");
Console.WriteLine();
//#4
int res;
while (true)
{
    Console.Write("Введите целое число: ");
    try
    {
        int chislo = int.Parse(Console.ReadLine());
        res = chislo;
        break;
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}. Пожалуйста, введите корректное целое число.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
    }
}
Console.WriteLine($"Вы ввели корректное число: {res}");