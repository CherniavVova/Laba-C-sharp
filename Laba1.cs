using System;

namespace Lab1_Variant20
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Лабораторная работа №1. Вариант 20 ===\n");


            // ЗАДАЧА 1. Вычисление выражений

            Console.WriteLine("--- Задача 1 ---");
            Console.WriteLine("Введите исходные данные для n и m:");
            
            Console.Write("n = ");
            int n_init = int.Parse(Console.ReadLine());
            
            Console.Write("m = ");
            int m_init = int.Parse(Console.ReadLine());

            // Выражение 1: n++ * --m
            int n = n_init, m = m_init;
            int res1 = n++ * --m; 

            Console.WriteLine($"1) n++ * --m = {res1} (после вычисления: n={n}, m={m})");

            // Выражение 2: n-- < m++
            n = n_init; m = m_init; 
            bool res2 = n-- < m++;
            Console.WriteLine($"2) n-- < m++ = {res2} (после вычисления: n={n}, m={m})");

            // Выражение 3: --n > --m
            n = n_init; m = m_init; 
            bool res3 = --n > --m;
            Console.WriteLine($"3) --n > --m = {res3} (после вычисления: n={n}, m={m})");
            



            // ЗАДАЧА 2. Принадлежность точки области

            Console.WriteLine("\n--- Задача 2 ---");
            Console.WriteLine("Введите координаты точки X1 и Y1:");
            
            Console.Write("X1 = ");
            double x1 = double.Parse(Console.ReadLine());
            
            Console.Write("Y1 = ");
            double y1 = double.Parse(Console.ReadLine());

            bool isInRegion = (x1 * x1 + y1 * y1 <= 4); 
            
            Console.WriteLine($"Точка ({x1}, {y1}) принадлежит заштрихованной области: {isInRegion}");



            // ЗАДАЧА 3. Вычисление с float и double

            Console.WriteLine("\n--- Задача 3 ---");
            double a = 1000;
            double b = 0.0001;


            double y_double = Math.Sqrt(a) + Math.Pow(b, 2);
            Console.WriteLine($"Результат вычисления для double: {y_double}");


            float a_float = (float)a;
            float b_float = (float)b;
            float y_float = (float)Math.Sqrt(a_float) + (float)Math.Pow(b_float, 2);
            Console.WriteLine($"Результат вычисления для float:  {y_float}");

            Console.WriteLine("\nОбъяснение результатов:");
            Console.WriteLine("Тип double занимает 8 байт и обеспечивает высокую точность (до 15-16 знаков).");
            Console.WriteLine("Тип float занимает 4 байта и имеет меньшую точность (до 7 знаков).");
            Console.WriteLine("Из-за потери точности при приведении к float и меньшего объема памяти, результат для float может незначительно отличаться от double.");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}