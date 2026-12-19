using System;

/* ============================================================
   ЧАСТЬ 1 и ЧАСТЬ 2: Класс Diapason
   Атрибуты: double x, double y (начало и конец диапазона)
   ============================================================ */
public class Diapason
{
    // Закрытые атрибуты
    private double x;
    private double y;

    // Статическое поле для подсчёта количества созданных объектов
    public static int Count { get; private set; } = 0;

    // Конструктор без параметров
    public Diapason()
    {
        x = 0;
        y = 0;
        Count++;
    }

    // Конструктор с параметрами (используем свойства для инициализации)
    public Diapason(double x, double y)
    {
        X = x;
        Y = y;
        Count++;
    }

    // Свойства
    public double X
    {
        get => x;
        set => x = value;
    }

    public double Y
    {
        get => y;
        set => y = value;
    }

    // Метод вывода атрибутов
    public void Display()
    {
        Console.WriteLine($"Диапазон: [{x:F2}; {y:F2}]");
    }

    // ---------- ЧАСТЬ 1: Метод класса ----------
    // Проверяет, попадает ли заданное число в диапазон
    public bool IsInRange(double value)
    {
        double min = Math.Min(x, y);
        double max = Math.Max(x, y);
        return value >= min && value <= max;
    }

    // ---------- ЧАСТЬ 1: Статическая функция ----------
    public static bool IsInRange(Diapason d, double value)
    {
        double min = Math.Min(d.x, d.y);
        double max = Math.Max(d.x, d.y);
        return value >= min && value <= max;
    }

    // ==========================================================
    // ЧАСТЬ 2: Перегруженные операции
    // ==========================================================

    // Унарная операция ! — длина диапазона (результат double)
    public static double operator !(Diapason d)
    {
        return Math.Abs(d.y - d.x);
    }

    // Унарная операция ++ — увеличить координаты на 1
    public static Diapason operator ++(Diapason d)
    {
        return new Diapason(d.x + 1, d.y + 1);
    }

    // Явное приведение к int — целая часть координаты x
    public static explicit operator int(Diapason d)
    {
        return (int)d.x;
    }

    // Неявное приведение к double — координата y
    public static implicit operator double(Diapason d)
    {
        return d.y;
    }

    // Бинарная операция + (лево-сторонняя): Diapason + int
    public static Diapason operator +(Diapason d, int value)
    {
        return new Diapason(d.x + value, d.y + value);
    }

    // Бинарная операция + (право-сторонняя): int + Diapason
    public static Diapason operator +(int value, Diapason d)
    {
        return new Diapason(d.x + value, d.y + value);
    }

    // Бинарная операция < — попадает ли число в диапазон
    public static bool operator <(Diapason d, int value)
    {
        double min = Math.Min(d.x, d.y);
        double max = Math.Max(d.x, d.y);
        return value >= min && value <= max;
    }

    // Парный оператор > (обязателен в C#)
    public static bool operator >(Diapason d, int value)
    {
        return !(d < value);
    }
}


/* ============================================================
   ЧАСТЬ 3: Класс-коллекция DiapasonArray
   ============================================================ */
public class DiapasonArray
{
    private Diapason[] arr; // одномерный массив (без стандартных коллекций)

    // Статическое поле для подсчёта объектов коллекции
    public static int Count { get; private set; } = 0;

    // 1. Конструктор без параметров
    public DiapasonArray()
    {
        arr = new Diapason[0];
        Count++;
    }

    // 2. Конструктор с параметрами — заполнение случайными значениями
    public DiapasonArray(int size)
    {
        Random rnd = new Random();
        arr = new Diapason[size];
        for (int i = 0; i < size; i++)
        {
            double x = Math.Round(rnd.NextDouble() * 100, 2);
            double y = Math.Round(rnd.NextDouble() * 100, 2);
            arr[i] = new Diapason(x, y);
        }
        Count++;
    }

    // 3. Конструктор с параметрами — заполнение с клавиатуры
    public DiapasonArray(int size, bool fromKeyboard)
    {
        arr = new Diapason[size];
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine($"  Диапазон №{i + 1}:");
            Console.Write("    x = ");
            double x = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("    y = ");
            double y = double.Parse(Console.ReadLine() ?? "0");
            arr[i] = new Diapason(x, y);
        }
        Count++;
    }

    // Индексатор с проверкой выхода за пределы
    public Diapason this[int index]
    {
        get
        {
            if (index < 0 || index >= arr.Length)
                throw new ArgumentException(
                    $"Индекс {index} выходит за пределы массива (0..{arr.Length - 1})");
            return arr[index];
        }
        set
        {
            if (index < 0 || index >= arr.Length)
                throw new ArgumentException(
                    $"Индекс {index} выходит за пределы массива (0..{arr.Length - 1})");
            arr[index] = value;
        }
    }

    // 4. Метод просмотра элементов массива
    public void Display()
    {
        if (arr.Length == 0)
        {
            Console.WriteLine("  (массив пуст)");
            return;
        }
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"  [{i}] ");
            arr[i].Display();
        }
    }

    public int Length => arr.Length;
}


/* ============================================================
   Класс пользовательского интерфейса (ввод/вывод)
   ============================================================ */
public static class UserInterface
{
    public static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 55));
        Console.WriteLine("  " + title);
        Console.WriteLine(new string('=', 55));
    }
}


/* ============================================================
   Главная программа
   ============================================================ */
public class Program
{
    // Функция для выполнения задания варианта 5 (Часть 3):
    // "Максимальное значение" — диапазон с максимальным значением правой границы (y)
    public static Diapason FindMaxDiapason(DiapasonArray array)
    {
        if (array.Length == 0)
            throw new ArgumentException("Массив пуст — нечего анализировать");

        Diapason max = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i].Y > max.Y)
                max = array[i];
        }
        return max;
    }

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;


        // ЧАСТЬ 1. Демонстрация класса Diapason

        UserInterface.PrintHeader("ЧАСТЬ 1. Класс Diapason");

        Diapason d1 = new Diapason(1.5, 10.5);
        Diapason d2 = new Diapason(-5.0, 5.0);
        Diapason d3 = new Diapason();

        Console.WriteLine("Созданные объекты:");
        d1.Display();
        d2.Display();
        d3.Display();
        Console.WriteLine($"\nКоличество созданных объектов Diapason: {Diapason.Count}");
        Console.WriteLine("\n--- Метод класса IsInRange ---");
        Console.WriteLine($"  Попадает ли 3 в d1?   -> {d1.IsInRange(3)}");
        Console.WriteLine($"  Попадает ли 15 в d1?  -> {d1.IsInRange(15)}");
        Console.WriteLine($"  Попадает ли 0 в d2?   -> {d2.IsInRange(0)}");
        Console.WriteLine("\n--- Статическая функция IsInRange ---");
        Console.WriteLine($"  Попадает ли 3 в d1?   -> {Diapason.IsInRange(d1, 3)}");
        Console.WriteLine($"  Попадает ли 100 в d2? -> {Diapason.IsInRange(d2, 100)}");

  
        // ЧАСТЬ 2. Демонстрация перегруженных операций

        UserInterface.PrintHeader("ЧАСТЬ 2. Перегруженные операции");

        Diapason a = new Diapason(2.7, 8.3);
        Console.WriteLine("Исходный объект a:");
        a.Display();

        double length = !a;
        Console.WriteLine($"\n  Длина (!a)        = {length:F2}");

        a++;
        Console.WriteLine("\nПосле a++ :");
        a.Display();

        int intPart = (int)a;
        Console.WriteLine($"\n  (int)a (цел.ч.x)  = {intPart}");

        double yVal = a;
        Console.WriteLine($"  (double)a (y)     = {yVal:F2}");

        Diapason c = a + 5;
        Console.WriteLine("\nПосле a + 5 :");
        c.Display();

        Diapason e = 10 + a;
        Console.WriteLine("\nПосле 10 + a :");
        e.Display();
        Console.WriteLine($"\n  Попадает ли 5 в a?   (a < 5)   -> {a < 5}");
        Console.WriteLine($"  Попадает ли 100 в a? (a < 100) -> {a < 100}");

        Console.WriteLine($"\nОбщее количество объектов Diapason: {Diapason.Count}");


        // ЧАСТЬ 3. Демонстрация класса-коллекции DiapasonArray

        UserInterface.PrintHeader("ЧАСТЬ 3. Класс-коллекция DiapasonArray");
        Console.WriteLine("Массив из 5 случайных диапазонов:");
        DiapasonArray arr1 = new DiapasonArray(5);
        arr1.Display();
        Console.WriteLine("\nВведите 3 диапазона вручную:");
        DiapasonArray arr2 = new DiapasonArray(3, true);
        Console.WriteLine("\nВведённый массив:");
        arr2.Display();
        Console.WriteLine("\n--- Демонстрация индексатора ---");
        Console.WriteLine("  Первый элемент arr1:");
        arr1[0].Display();

        try
        {
            var bad = arr1[100];
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  Ошибка при обращении к arr1[100]: {ex.Message}");
        }
        Console.WriteLine("\n--- Поиск максимального значения ---");
        Diapason maxD = FindMaxDiapason(arr1);
        Console.WriteLine("  Диапазон с максимальным значением правой границы:");
        Console.Write("  ");
        maxD.Display();
        Console.WriteLine($"\nИТОГО:");
        Console.WriteLine($"  Создано объектов Diapason     : {Diapason.Count}");
        Console.WriteLine($"  Создано объектов DiapasonArray: {DiapasonArray.Count}");
    }
}