using System;

class Program
{
    // Функция для вычисления факториала
    static double Factorial(int n)
    {
        if (n == 0) return 1;
        double result = 1;
        for (int i = 1; i <= n; i++)
            result *= i;
        return result;
    }

    // Функция для вычисления n-го члена ряда Маклорена (пример для e^x)
    static double GetNthTerm(double x, int n)
    {
        return Math.Pow(x, n) / Factorial(n);
    }

    // Функция для вычисления суммы ряда с заданной точностью
    static double CalculateSeries(double x, double epsilon)
    {
        double sum = 0;
        double term = 1; // Первый член ряда
        int n = 0;

        while (Math.Abs(term) >= epsilon)
        {
            sum += term;
            n++;
            term = Math.Pow(x, n) / Factorial(n); // Вычисление следующего члена
        }
        return sum;
    }

    static void Main()
    {
        Console.WriteLine("Input x:");
        double x = double.Parse(Console.ReadLine());

        // Вычисление с заданной точностью
        Console.WriteLine("Enter the accuracy (e < 0.01):");
        double epsilon = double.Parse(Console.ReadLine());
        if (epsilon >= 0.01)
        {
            Console.WriteLine("The accuracy should be less 0.01");
            return;
        }

        double result = CalculateSeries(x, epsilon);
        Console.WriteLine($"The value of the function with precision {epsilon}: {result}");

        // Вычисление n-го члена
        Console.WriteLine("\nEnter the row member number (n):");
        int n = int.Parse(Console.ReadLine());
        double nthTerm = GetNthTerm(x, n);
        Console.WriteLine($"Meaning {n}-th member of the row: {nthTerm}");
    }
}

// Задание 2.

/*

using System;

class Program
{
    static void Main()
    {
        // Получаем номер билета от пользователя
        Console.Write("Enter the six-digit ticket number: ");
        int ticket = int.Parse(Console.ReadLine());

        // Проверяем корректность ввода
        if (ticket < 100000 || ticket > 999999)
        {
            Console.WriteLine("Error: Enter the correct six-digit number");
            return;
        }

        // Получаем цифры билета с помощью операций / и %
        int digit1 = ticket / 100000;
        int digit2 = (ticket / 10000) % 10;
        int digit3 = (ticket / 1000) % 10;
        int digit4 = (ticket / 100) % 10;
        int digit5 = (ticket / 10) % 10;
        int digit6 = ticket % 10;

        // Вычисляем суммы
        int sumFirst = digit1 + digit2 + digit3;
        int sumLast = digit4 + digit5 + digit6;

        // Выводим результат
        if (sumFirst == sumLast)
        {
            Console.WriteLine("True");
        }
        else
        {
            Console.WriteLine("False");
        }
    }
}

// Задание 3.

using System;

class Program
{
    static void Main()
    {
        // Ввод чисел
        Console.Write("Enter the numerator M: ");
        int m = int.Parse(Console.ReadLine());

        Console.Write("Enter the denominator N: ");
        int n = int.Parse(Console.ReadLine());

        if (n == 0)
        {
            Console.WriteLine("The denominator cannot be equal to 0!");
            return;
        }

        // Находим НОД
        int gcd = FindGCD(m, n);

        // Сокращаем дробь
        int numerator = m / gcd;
        int denominator = n / gcd;

        // Обработка знака
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        // Выводим результат
        Console.WriteLine($"Result: {numerator} / {denominator}");
    }

    // Метод для нахождения НОД (алгоритм Евклида)
    static int FindGCD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
}

// Задание 4.

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Pick a number between 0 and 63. I'll try to guess it.");
        Console.WriteLine("Answer '1' (yes) or '0' (no) to my questions.");

        int lower = 0;
        int upper = 63;

        for (int i = 0; i < 6; i++)
        {
            int guess = (lower + upper) / 2;
            Console.Write($"Is your number greater than {guess}? (1/0): ");
            int answer = int.Parse(Console.ReadLine());

            if (answer == 1)
            {
                lower = guess + 1;
            }
            else
            {
                upper = guess;
            }
        }

        Console.WriteLine($"Your number: {lower}");
    }
}

// Задание 5.

using System;

class CoffeeMachine
{
    // Основные параметры напитков
    private const int AMERICANO_WATER = 300;
    private const int LATTE_WATER = 30;
    private const int LATTE_MILK = 270;

    private const int AMERICANO_PRICE = 150;
    private const int LATTE_PRICE = 170;

    private int water;
    private int milk;
    private int americanoCount = 0;
    private int latteCount = 0;
    private int totalIncome = 0;

    public void Start()
    {
        Console.Write("Enter the amount of water in ml: ");
        water = int.Parse(Console.ReadLine());

        Console.Write("Enter the amount of milk in ml: ");
        milk = int.Parse(Console.ReadLine());

        ProcessOrders();
    }

    private void ProcessOrders()
    {
        while (true)
        {
            bool canMakeAmericano = (water >= AMERICANO_WATER);
            bool canMakeLatte = (water >= LATTE_WATER && milk >= LATTE_MILK);

            if (!canMakeAmericano && !canMakeLatte)
            {
                GenerateReport();
                break;
            }

            Console.Write("Select a drink (1 — Americano, 2 — Latte): ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    MakeAmericano();
                    break;
                case 2:
                    MakeLatte();
                    break;
                default:
                    Console.WriteLine("Wrong choice");
                    break;
            }
        }
    }

    private void MakeAmericano()
    {
        if (water >= AMERICANO_WATER)
        {
            water -= AMERICANO_WATER;
            americanoCount++;
            totalIncome += AMERICANO_PRICE;
            Console.WriteLine("Your drink is ready.");
        }
        else
        {
            Console.WriteLine("Not enough water");
        }
    }

    private void MakeLatte()
    {
        if (water >= LATTE_WATER && milk >= LATTE_MILK)
        {
            water -= LATTE_WATER;
            milk -= LATTE_MILK;
            latteCount++;
            totalIncome += LATTE_PRICE;
            Console.WriteLine("Your drink is ready.");
        }
        else if (water < LATTE_WATER)
        {
            Console.WriteLine("Not enough water");
        }
        else
        {
            Console.WriteLine("Not enough milk");
        }
    }

    private void GenerateReport()
    {
        Console.WriteLine("*Report*");
         Console.WriteLine("The ingredients have run out");
         Console.WriteLine($"Ingredients left:");
         Console.WriteLine($"Water: {water} ml");
         Console.WriteLine($"Milk: {milk} ml");
         Console.WriteLine($"Americano mugs made: {americanoCount}");
         Console.WriteLine($"Latte mugs made: {latteCount}");
         Console.WriteLine($"Total: {totalIncome} rubles.");
    }

    static void Main()
    {
        CoffeeMachine machine = new CoffeeMachine();
        machine.Start();
    }
}

// Задание 6.

using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the number of bacteria: ");
        int bacteria = int.Parse(Console.ReadLine());

        Console.Write("Enter the amount of antibiotic: ");
        int antibiotic = int.Parse(Console.ReadLine());

        int hour = 1;
        int killPower = 10; // Начальная сила антибиотика

        while (bacteria > 0 && killPower > 0)
        {
            // Бактерии удваиваются
            bacteria *= 2;
            
            // Действие антибиотика
            int killed = antibiotic * killPower;
            if (killed > bacteria)
                bacteria = 0;
            else
                bacteria -= killed;

            Console.WriteLine($"There are no bacteria left after {hour} hour {bacteria}");

            // Уменьшаем силу антибиотика
            killPower--;
            hour++;

            // Проверяем условия завершения
            if (bacteria <= 0 || killPower <= 0)
                break;
        }
    }
}

// Задание 7.

using System;

class Program
{
    static void Main()
    {
        // Ввод данных
        Console.Write("Enter the number of modules (n): ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Enter the size a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter the size b: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Enter the width of the w field: ");
        int w = int.Parse(Console.ReadLine());

        Console.Write("Enter the height of the h field: ");
        int h = int.Parse(Console.ReadLine());

        // Вычисление максимальной толщины защиты
        int maxD = CalculateMaxProtection(n, a, b, w, h);

        Console.WriteLine($"Maximum protection thickness: {maxD}");
    }

    static int CalculateMaxProtection(int n, int a, int b, int w, int h)
    {
        int maxD = 0;
        
        // Перебираем возможные значения d
        for (int d = 0; d <= Math.Min(w, h); d++)
        {
            int moduleWidth = a + 2 * d;
            int moduleHeight = b + 2 * d;
            
            // Проверяем оба варианта ориентации
            bool canPlace1 = CanPlace(n, moduleWidth, moduleHeight, w, h);
            bool canPlace2 = CanPlace(n, moduleHeight, moduleWidth, w, h);
            
            if (canPlace1 || canPlace2)
            {
                maxD = d;
            }
            else
            {
                break;
            }
        }
        
        return maxD;
    }

    static bool CanPlace(int n, int moduleWidth, int moduleHeight, int fieldWidth, int fieldHeight)
    {
        if (moduleWidth > fieldWidth || moduleHeight > fieldHeight)
            return false;
            
        int modulesPerRow = fieldWidth / moduleWidth;
        int modulesPerColumn = fieldHeight / moduleHeight;
        
        return modulesPerRow * modulesPerColumn >= n;
    }
}

*/