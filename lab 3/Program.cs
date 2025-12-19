using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Лабораторная работа 3");
                Console.WriteLine("1. Вычислить натуральное число n");
                Console.WriteLine("2. Найти значение n‼");
                Console.WriteLine("3. Найти все числа Армстронга");
                Console.WriteLine("4. Найти все пары дружественных чисел");
                Console.WriteLine("5. Вычислить x^n");
                Console.WriteLine("6. Вывести все номера счастливых билетови");
                Console.WriteLine("7. Найти n-е по порядку число Фибоначч");
                Console.WriteLine("8. Вычислить по схеме Горнера функцию");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите задание (1-8): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1();
                        break;

                    case "2":
                        Task2();
                        break;

                    case "3":
                        Task3();
                        break;

                    case "4":
                        Task4();
                        break;

                    case "5":
                        Task5();
                        break;

                    case "6":
                        Task6();
                        break;

                    case "7":
                        Task7();
                        break;


                    case "8":
                        Task8();
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы");
                        return;

                    default:
                        Console.WriteLine("Неверный номер. Повторите попытку");
                        break;
                }

                Console.WriteLine("\nНажмите для продолжения");
                Console.ReadKey();
            }
        }
        static void Task1()
        {
            int n = GetNumber("Введите натуральное число n: ");

            if (n <= 0)
            {
                Console.WriteLine("Ошибка! Число должно быть натуральным (> 0). Введите число:");
                return;
            }

            long sum = 0;
            for (int i = 1; i <= n; i++)
            {
                long product = 1;
                for (int j = i; j <= 2 * i; j++)
                {
                    product *= j;
                }
                sum += product;

                Console.Write($"{i}·({i}+1)·...·(2·{i})");
                if (i < n) Console.Write(" + ");
            }

            Console.WriteLine($"\n\nСумма ряда: {sum}");
        }
        static int GetNumber(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(input, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task2()
        {
            int n = Check("Введите натуральное число n: ");
            if (n < 1)
            {
                Console.WriteLine("Число должно быть натуральным ≥ 1");
                return;
            }

            long res = 1;

            if (n % 2 == 0)
            {
                for (int i = 2; i <= n; i += 2)
                {
                    res *= i;
                }
            }
            else
            {
                for (int i = 1; i <= n; i += 2)
                {
                    res *= i;
                }
            }
            Console.WriteLine($"\n{n}!! = {res}");
        }
        static int Check(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(input, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task3()
        {
            int a = CheckNumber("Введите начало диапазона a: ");
            int b = CheckNumber("Введите конец диапазона b: ");

            if (a > b)
            {
                Console.WriteLine("Ошибка! a должно быть < или = b. Введите диапазон: ");
                return;
            }

            Console.WriteLine($"\nЧисла Армстронга в диапазоне [{a}, {b}]:");

            bool found = false;

            for (int num = a; num <= b; num++)
            {
                if (IsArmstrong(num))
                {
                    Console.WriteLine(num);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Чисел Армстронга не найдено");
            }
        }
        static bool IsArmstrong(int number)
        {
            int sum = 0;
            int temp = number;
            int digits = number.ToString().Length;

            while (temp > 0)
            {
                int digit = temp % 10;
                sum += (int)Math.Pow(digit, digits);
                temp /= 10;
            }

            return sum == number;
        }
        static int CheckNumber(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(input, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task4()
        {
            int a = CheckInput("Введите начало диапазона a: ");
            int b = CheckInput("Введите начало диапазона b: ");

            if (a > b)
            {
                int temp = a;
                a = b;
                b = temp;
            }

            Console.WriteLine($"\nДружественные пары от {a} до {b}:");

            for (int x = a; x <= b; x++)
            {
                for (int y = x + 1; y <= b; y++)
                {
                    if (SumDiv(x) == y && SumDiv(y) == x)
                    {
                        Console.WriteLine($"{x} и {y} дружественные пары");
                    }
                }
            }
        }
        static int SumDiv(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n / 2; i++)
            {
                if (n % i == 0) sum += i;
            }
            return sum;
        }
        static int CheckInput(string text)
        {
            Console.Write(text);
            while (true)
            {
                string s = Console.ReadLine();
                if (s == "")
                {
                    Console.Write("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(s, out int n))
                    return n;
                else
                    Console.Write("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task5()
        {
            double x = check("Введите число x: ");
            int n = GetPower("Введите степень n: ");

            double result = 1;

            if (n >= 0)
            {
                for (int i = 0; i < n; i++)
                {
                    result *= x;
                }
            }
            else
            {
                for (int i = 0; i < -n; i++)
                {
                    result *= x;
                }
                result = 1 / result;
            }

            Console.WriteLine($"\n{x}^{n} = {result}");
        }
        static double check(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (double.TryParse(input, out double n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }
        static int GetPower(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(input, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Введите целую степень!");
            }
        }

        static void Task6()
        {
            int from = checkTicket("Начальный номер (000000): ", 0, 0);
            int to = checkTicket("Конечный номер (999999): ", 999999, 999999);

            Console.WriteLine($"\nСчастливые билеты от {from:D6} до {to:D6}:\n");

            int count = 0;

            for (int i = from; i <= to; i++)
            {
                string ticket = i.ToString("D6");


                int sum1 = 0, sum2 = 0;

                for (int j = 0; j < 3; j++)
                    sum1 += ticket[j] - '0';

                for (int j = 3; j < 6; j++)
                    sum2 += ticket[j] - '0';

                if (sum1 == sum2)
                {
                    Console.Write($"{ticket} ");
                    count++;

                    if (count % 10 == 0)
                        Console.WriteLine();
                }
            }

            Console.WriteLine($"\n\nНайдено: {count} счастливых билетов");
        }
        static int checkTicket(string text, int min, int max)
        {
            Console.Write(text);
            while (true)
            {
                string s = Console.ReadLine();

                if (s == "")
                    return min; // По умолчанию

                if (int.TryParse(s, out int n) && n >= min && n <= max)
                    return n;
                else
                    Console.Write($"Число от {min} до {max}: ");
            }
        }

        static void Task7()
        {
            int n = checkFb("Введите n: ");

            if (n < 1)
            {
                Console.WriteLine("Ошибка! n должно быть ≥ 1. Введите число: ");
                return;
            }

            long f1 = 1, f2 = 1, fn = 1;

            for (int i = 3; i <= n; i++)
            {
                fn = f1 + f2;
                f1 = f2;
                f2 = fn;
            }

            Console.WriteLine($"\nF{n} = {fn}");
        }
        static int checkFb(string text)
        {
            Console.Write(text);
            while (true)
            {
                string s = Console.ReadLine();
                if (s == "")
                {
                    Console.Write("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(s, out int n))
                    return n;
                else
                    Console.Write("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task8()
        {
            double x = checkInp("Введите x: ");

            double result = 0;

            for (int i = 1; i <= 11; i++)
            {
                result = result * x + i;
            }

            Console.WriteLine($"\ny = {result:F6}");
        }
        static double checkInp(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (double.TryParse(input, out double n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }
    } 
}
