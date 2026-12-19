using System;

namespace Lab3_SeriesCalculation
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 0.1;       
            double b = 1.0;      
            int k = 10;           
            int n = 30;           
            double eps = 0.0001;  
            double step = (b - a) / k;
            Console.WriteLine("Вычисление функции");
            Console.WriteLine(new string('-', 65));
            Console.WriteLine("{0,-10} {1,-15} {2,-15} {3,-15}", "X", "SN", "SE", "Y");
            Console.WriteLine(new string('-', 65));


            for (int i = 0; i <= k; i++)
            {
                double x = a + i * step;
                double SN = CalculateSN(x, n);
                double SE = CalculateSE(x, eps);
                double Y = ExactFunction(x);
                Console.WriteLine("{0,-10:F4} {1,-15:F8} {2,-15:F8} {3,-15:F8}", x, SN, SE, Y);
            }
            
            Console.WriteLine(new string('-', 65));
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }


        static double ExactFunction(double x)
        {
            return Math.Sin(x);
        }


        static double CalculateSN(double x, int n)
        {
            double sum = 0;
            double term = x; 
            sum += term;

            for (int m = 1; m < n; m++)
            {

                term = term * (-x * x) / (2 * m * (2 * m + 1));
                sum += term;
            }
            return sum;
        }

        static double CalculateSE(double x, double eps)
        {
            double sum = 0;
            double term = x; 
            int m = 0;
            sum += term;

            while (Math.Abs(term) >= eps)
            {
                m++;

                term = term * (-x * x) / (2 * m * (2 * m + 1));
                sum += term;
            }
            return sum;
        }
    }
}