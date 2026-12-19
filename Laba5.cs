using System;
using System.Text.RegularExpressions;

namespace PracticalWork_5_6
{
    class Program
    {
        static int[,] array2D;
        static int[][] jaggedArray;
        static string currentString = "";
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                PrintMenu("ГЛАВНОЕ МЕНЮ (Вариант 20)", 
                          "1. Работа с двумерным массивом", 
                          "2. Работа с рваным массивом", 
                          "3. Работа со строками", 
                          "4. Выход");

                int choice = ReadInt("Выберите пункт меню: ", 1, 4);
                switch (choice)
                {
                    case 1: Handle2DArrayMenu(); break;
                    case 2: HandleJaggedArrayMenu(); break;
                    case 3: HandleStringMenu(); break;
                    case 4: exit = true; break;
                }
            }
        }

        #region Вспомогательные методы и демонстрация типов функций
        static void PrintMenu(string title, params string[] items)
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(title.ToUpper());
            Console.WriteLine(new string('-', 40));
            for (int i = 0; i < items.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i]}");
            }
            Console.WriteLine(new string('-', 40));
        }
        static int ReadInt(string message, int min = int.MinValue, int max = int.MaxValue)
        {
            int result;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out result))
                {
                    if (result >= min && result <= max) return result;
                    Console.WriteLine($"Ошибка! Число должно быть в диапазоне от {min} до {max}.");
                }
                else
                {
                    Console.WriteLine("Ошибка! Необходимо ввести целое число.");
                }
            }
        }
        static void Print(string message) => Console.WriteLine(message);
        static void Print(string message, int value) => Console.WriteLine($"{message}: {value}");
        static void Print(string message, string value) => Console.WriteLine($"{message}: {value}");
        static int[,] GenerateRandom2DArray(int rows = 4, int cols = 4, int min = 0, int max = 10)
        {
            int[,] arr = new int[rows, cols];
            Random rnd = new Random();
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    arr[i, j] = rnd.Next(min, max + 1);
            return arr;
        }
        static int RecursiveMax(int[] arr, int index, int currentMax)
        {
            if (index == arr.Length) return currentMax;
            int newMax = arr[index] > currentMax ? arr[index] : currentMax;
            return RecursiveMax(arr, index + 1, newMax);
        }

        #endregion

        #region 1. Двумерный массив (Вариант 20: Добавить строки после каждой четной строки)

        static void Handle2DArrayMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                PrintMenu("ДВУМЕРНЫЙ МАССИВ",
                          "1. Создать вручную",
                          "2. Создать случайно",
                          "3. Выполнить задание (добавить строки после четных)",
                          "4. Вывести массив на печать",
                          "5. Назад");

                int choice = ReadInt("Выберите пункт: ", 1, 5);
                switch (choice)
                {
                    case 1:
                        int r = ReadInt("Кол-во строк: ", 1, 20);
                        int c = ReadInt("Кол-во столбцов: ", 1, 20);
                        array2D = new int[r, c];
                        Fill2DArrayManual(array2D);
                        break;
                    case 2:
                        array2D = GenerateRandom2DArray();
                        Print("Массив успешно сгенерирован.");
                        Console.ReadKey();
                        break;
                    case 3:
                        Process2DArray();
                        break;
                    case 4:
                        Print2DArray(array2D);
                        break;
                    case 5:
                        back = true;
                        break;
                }
            }
        }
        static void Fill2DArrayManual(int[,] arr)
        {
            for (int i = 0; i < arr.GetLength(0); i++)
                for (int j = 0; j < arr.GetLength(1); j++)
                    arr[i, j] = ReadInt($"arr[{i}, {j}] = ");
        }

        static void Print2DArray(int[,] arr)
        {
            if (arr == null || arr.Length == 0)
            {
                Print("Массив пуст или не создан!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("\nТекущий двумерный массив:");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write($"{arr[i, j],5}");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }

        static void Process2DArray()
        {
            if (array2D == null || array2D.Length == 0)
            {
                Print("Ошибка: Сначала создайте массив!");
                Console.ReadKey();
                return;
            }
            int rowsToAdd = ReadInt("Сколько строк добавлять после каждой четной строки? ", 1, 5);
            int oldRows = array2D.GetLength(0);
            int cols = array2D.GetLength(1);
            int evenRowsCount = 0;
            for (int i = 0; i < oldRows; i++)
            {
                if (i % 2 != 0) evenRowsCount++;
            }
            int newRowsCount = oldRows + evenRowsCount * rowsToAdd;
            int[,] newArr = new int[newRowsCount, cols];
            
            int currentRow = 0;
            for (int i = 0; i < oldRows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    newArr[currentRow, j] = array2D[i, j];
                }
                currentRow++;
                if (i % 2 != 0)
                {
                    for (int k = 0; k < rowsToAdd; k++)
                    {

                        for (int j = 0; j < cols; j++)
                        {
                            newArr[currentRow, j] = 0; 
                        }
                        currentRow++;
                    }
                }
            }

            array2D = newArr;
            Print("Задание выполнено. Новые строки добавлены.");
            Console.ReadKey();
        }
        #endregion
        #region 2. Рваный массив (Вариант 20: Добавить К строк, начиная с номера N)
        static void HandleJaggedArrayMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                PrintMenu("РВАНЫЙ МАССИВ",
                          "1. Создать вручную",
                          "2. Создать случайно",
                          "3. Выполнить задание (добавить К строк с номера N)",
                          "4. Вывести массив на печать",
                          "5. Назад");

                int choice = ReadInt("Выберите пункт: ", 1, 5);
                switch (choice)
                {
                    case 1:
                        int r = ReadInt("Кол-во строк: ", 1, 20);
                        jaggedArray = new int[r][];
                        FillJaggedArrayManual(jaggedArray);
                        break;
                    case 2:
                        jaggedArray = GenerateRandomJaggedArray();
                        Print("Массив успешно сгенерирован.");
                        Console.ReadKey();
                        break;
                    case 3:
                        ProcessJaggedArray();
                        break;
                    case 4:
                        PrintJaggedArray(jaggedArray);
                        break;
                    case 5:
                        back = true;
                        break;
                }
            }
        }
        static void FillJaggedArrayManual(int[][] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                int cols = ReadInt($"Кол-во элементов в строке {i}: ", 1, 10);
                arr[i] = new int[cols];
                for (int j = 0; j < cols; j++)
                    arr[i][j] = ReadInt($"arr[{i}][{j}] = ");
            }
        }

        static int[][] GenerateRandomJaggedArray(int rows = 4)
        {
            int[][] arr = new int[rows][];
            Random rnd = new Random();
            for (int i = 0; i < rows; i++)
            {
                int cols = rnd.Next(1, 6);
                arr[i] = new int[cols];
                for (int j = 0; j < cols; j++)
                    arr[i][j] = rnd.Next(0, 10);
            }
            return arr;
        }

        static void PrintJaggedArray(int[][] arr)
        {
            if (arr == null || arr.Length == 0)
            {
                Print("Массив пуст или не создан!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nТекущий рваный массив:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"Строка {i} (Max эл: {RecursiveMax(arr[i], 0, arr[i][0])}):\t");
                foreach (int val in arr[i])
                {
                    Console.Write($"{val,4}");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
        static void ProcessJaggedArray()
        {
            if (jaggedArray == null || jaggedArray.Length == 0)
            {
                Print("Ошибка: Сначала создайте массив!");
                Console.ReadKey();
                return;
            }

            int K = ReadInt("Сколько строк добавить (К)? ", 1, 5);
            int N = ReadInt($"Начиная с какого индекса (N от 0 до {jaggedArray.Length})? ", 0, jaggedArray.Length);

            int[][] newArr = new int[jaggedArray.Length + K][];
            Random rnd = new Random();


            for (int i = 0; i < N; i++)
            {
                newArr[i] = jaggedArray[i];
            }


            for (int i = 0; i < K; i++)
            {
                int newCols = rnd.Next(1, 5);
                newArr[N + i] = new int[newCols];
                for (int j = 0; j < newCols; j++)
                {
                    newArr[N + i][j] = rnd.Next(10, 99); 
                }
            }

            // Копируем часть после N
            for (int i = N; i < jaggedArray.Length; i++)
            {
                newArr[i + K] = jaggedArray[i];
            }
            jaggedArray = newArr;
            Print($"Задание выполнено. Добавлено {K} строк начиная с индекса {N}.");
            Console.ReadKey();
        }
        #endregion
        #region 3. Строки (Вариант 20: Самый короткий идентификатор)
        static void HandleStringMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                PrintMenu("ОБРАБОТКА СТРОК",
                          "1. Ввести строку вручную",
                          "2. Выбрать из тестового массива",
                          "3. Выполнить задание (Найти кратчайший идентификатор)",
                          "4. Назад");

                int choice = ReadInt("Выберите пункт: ", 1, 4);
                switch (choice)
                {
                    case 1:
                        Console.Write("Введите строку: ");
                        currentString = Console.ReadLine();
                        break;
                    case 2:
                        string[] testStrings = {
                            "static void PrintUpper string info12346: WriteLineToUpper info, 1234info.",
                            "int _myVar = 10; double x123 = 5.5; if (x123 > 0) return _myVar;",
                            "Здесь нет идентификаторов, только кириллица и цифры 123 456.",
                            "a b c _ d1 e22 f333"
                        };
                        
                        Console.WriteLine("Выберите тестовую строку:");
                        for (int i = 0; i < testStrings.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {testStrings[i]}");
                        }
                        int idx = ReadInt("Номер строки: ", 1, testStrings.Length) - 1;
                        currentString = testStrings[idx];
                        break;
                    case 3:
                        ProcessString();
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }

        static void ProcessString()
        {
            if (string.IsNullOrWhiteSpace(currentString))
            {
                Print("Ошибка: Строка пуста или не введена!");
                Console.ReadKey();
                return;
            }

            Print("Исходная строка", currentString);

            Regex regex = new Regex(@"\b[a-zA-Z_]\w*\b");
            MatchCollection matches = regex.Matches(currentString);

            if (matches.Count == 0)
            {
                Print("Результат: Идентификаторы в строке не найдены.");
            }
            else
            {
                string shortestId = null;
                

                foreach (Match match in matches)
                {
                    if (shortestId == null || match.Value.Length < shortestId.Length)
                    {
                        shortestId = match.Value;
                    }
                }

                Console.WriteLine($"Найдено идентификаторов: {matches.Count}");
                Print("Самый короткий идентификатор", shortestId);
            }
            Console.ReadKey();
        }

        #endregion
    }
}