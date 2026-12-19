using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace PracticalWork11
{    public class Person : IComparable<Person>
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString() => $"{Name}, {Age} лет";
        public override bool Equals(object obj)
        {
            if (obj is Person other)
                return Name == other.Name && Age == other.Age;
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Name, Age);

        public int CompareTo(Person other)
        {
            if (other == null) return 1;
            int res = Name.CompareTo(other.Name);
            return res != 0 ? res : Age.CompareTo(other.Age);
        }
    }

    public class Student : Person, IComparable<Student>
    {
        public int Group { get; set; }
        public double Rating { get; set; }

        public Student(string name, int age, int group, double rating) : base(name, age)
        {
            Group = group;
            Rating = rating;
        }
        public Person BasePerson => new Person(Name, Age);
        public override string ToString() => $"{base.ToString()}, Группа: {Group}, Рейтинг: {Rating:F1}";
        public override bool Equals(object obj)
        {
            if (obj is Student other)
                return base.Equals(other) && Group == other.Group && Rating == other.Rating;
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Group, Rating);
        public int CompareTo(Student other)
        {
            if (other == null) return 1;
            int res = base.CompareTo(other);
            if (res != 0) return res;
            res = Group.CompareTo(other.Group);
            return res != 0 ? res : Rating.CompareTo(other.Rating);
        }
    }
    class Task1_Hashtable
    {
        private Hashtable table = new Hashtable();
        private int idCounter = 1;

        public void Run()
        {
            Console.WriteLine("\n=== ЗАДАНИЕ 1. Hashtable ===");
            bool running = true;
            while (running)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1. Добавить объект");
                Console.WriteLine("2. Удалить объект по ключу");
                Console.WriteLine("3. Запрос 1: Количество студентов с рейтингом > 4.0");
                Console.WriteLine("4. Запрос 2: Печать всех элементов");
                Console.WriteLine("5. Запрос 3: Поиск по ключу");
                Console.WriteLine("6. Перебор элементов (foreach)");
                Console.WriteLine("7. Клонирование коллекции");
                Console.WriteLine("8. Поиск заданного элемента");
                Console.WriteLine("0. Выход из задания 1");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddElement(); break;
                    case "2": RemoveElement(); break;
                    case "3": Query1(); break;
                    case "4": Query2(); break;
                    case "5": Query3(); break;
                    case "6": ForeachLoop(); break;
                    case "7": CloneCollection(); break;
                    case "8": SearchElement(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        private void AddElement()
        {
            Console.Write("Введите имя студента: "); string name = Console.ReadLine();
            Console.Write("Введите возраст: "); int age = int.Parse(Console.ReadLine());
            Console.Write("Введите группу: "); int group = int.Parse(Console.ReadLine());
            Console.Write("Введите рейтинг: "); double rating = double.Parse(Console.ReadLine());
            Student st = new Student(name, age, group, rating);
            string key = $"ID_{idCounter++}";
            table.Add(key, st);
            Console.WriteLine($"Объект добавлен с ключом: {key}");
        }

        private void RemoveElement()
        {
            Console.Write("Введите ключ для удаления: ");
            string key = Console.ReadLine();
            if (table.Contains(key))
            {
                table.Remove(key);
                Console.WriteLine("Элемент удален.");
            }
            else Console.WriteLine("Ключ не найден.");
        }

        private void Query1()
        {
            int count = 0;
            foreach (DictionaryEntry entry in table)
            {
                if (entry.Value is Student st && st.Rating > 4.0) count++;
            }
            Console.WriteLine($"Количество студентов с рейтингом > 4.0: {count}");
        }

        private void Query2()
        {
            Console.WriteLine("--- Список всех элементов ---");
            foreach (DictionaryEntry entry in table)
            {
                Console.WriteLine($"[{entry.Key}]: {entry.Value}");
            }
        }

        private void Query3()
        {
            Console.Write("Введите ключ для поиска: ");
            string key = Console.ReadLine();
            if (table.Contains(key))
                Console.WriteLine($"Найдено: {table[key]}");
            else
                Console.WriteLine("Элемент не найден.");
        }

        private void ForeachLoop()
        {
            Console.WriteLine("--- Перебор foreach ---");
            foreach (DictionaryEntry entry in table)
            {
                Console.WriteLine($"Ключ: {entry.Key}, Значение: {entry.Value}");
            }
        }

        private void CloneCollection()
        {
            Hashtable clone = (Hashtable)table.Clone();
            Console.WriteLine($"Коллекция клонирована. Размер копии: {clone.Count}");
        }

        private void SearchElement()
        {
            Console.WriteLine("Поиск в Hashtable (перебор значений):");
            Console.Write("Введите имя студента для поиска: ");
            string searchName = Console.ReadLine();
            bool found = false;
            foreach (DictionaryEntry entry in table)
            {
                if (entry.Value is Student st && st.Name == searchName)
                {
                    Console.WriteLine($"Найдено: {entry.Value}");
                    found = true;
                    break;
                }
            }
            if (!found) Console.WriteLine("Не найдено.");
        }
    }
    class Task2_Queue
    {
        private Queue<Student> queue = new Queue<Student>();

        public void Run()
        {
            Console.WriteLine("\n=== ЗАДАНИЕ 2. Queue<T> ===");
            bool running = true;
            while (running)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1. Добавить объект (Enqueue)");
                Console.WriteLine("2. Удалить объект (Dequeue)");
                Console.WriteLine("3. Запрос 1: Количество студентов в определенной группе");
                Console.WriteLine("4. Запрос 2: Печать элементов очереди");
                Console.WriteLine("5. Запрос 3: Поиск элемента по имени");
                Console.WriteLine("6. Перебор элементов (foreach)");
                Console.WriteLine("7. Клонирование коллекции");
                Console.WriteLine("8. Сортировка коллекции");
                Console.WriteLine("9. Поиск заданного элемента (Contains)");
                Console.WriteLine("0. Выход из задания 2");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddElement(); break;
                    case "2": RemoveElement(); break;
                    case "3": Query1(); break;
                    case "4": Query2(); break;
                    case "5": Query3(); break;
                    case "6": ForeachLoop(); break;
                    case "7": CloneCollection(); break;
                    case "8": SortCollection(); break;
                    case "9": SearchElement(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        private void AddElement()
        {
            Console.Write("Введите имя: "); string name = Console.ReadLine();
            Console.Write("Введите возраст: "); int age = int.Parse(Console.ReadLine());
            Console.Write("Введите группу: "); int group = int.Parse(Console.ReadLine());
            Console.Write("Введите рейтинг: "); double rating = double.Parse(Console.ReadLine());
            queue.Enqueue(new Student(name, age, group, rating));
            Console.WriteLine("Объект добавлен в очередь.");
        }

        private void RemoveElement()
        {
            if (queue.Count > 0)
            {
                Student st = queue.Dequeue();
                Console.WriteLine($"Удален из начала очереди: {st}");
            }
            else Console.WriteLine("Очередь пуста.");
        }

        private void Query1()
        {
            Console.Write("Введите номер группы для подсчета: ");
            int g = int.Parse(Console.ReadLine());
            int count = queue.Count(st => st.Group == g);
            Console.WriteLine($"В группе {g} находится {count} студентов.");
        }

        private void Query2()
        {
            Console.WriteLine("--- Очередь ---");
            foreach (var st in queue) Console.WriteLine(st);
        }

        private void Query3()
        {
            Console.Write("Введите имя для поиска: ");
            string name = Console.ReadLine();
            var found = queue.FirstOrDefault(st => st.Name == name);
            if (found != null) Console.WriteLine($"Найдено: {found}");
            else Console.WriteLine("Не найдено.");
        }

        private void ForeachLoop()
        {
            Console.WriteLine("--- Перебор foreach ---");
            foreach (var st in queue) Console.WriteLine($"-> {st}");
        }

        private void CloneCollection()
        {
            Queue<Student> clone = new Queue<Student>(queue);
            Console.WriteLine($"Очередь клонирована. Размер копии: {clone.Count}");
        }

        private void SortCollection()
        {
            var list = queue.ToList();
            list.Sort();
            queue.Clear();
            foreach (var st in list) queue.Enqueue(st);
            Console.WriteLine("Очередь отсортирована.");
        }

        private void SearchElement()
        {
            Console.Write("Введите имя студента для поиска (Contains): ");
            string name = Console.ReadLine();
            Student searchObj = new Student(name, 0, 0, 0); 
            bool exists = queue.Any(st => st.Name == name);
            Console.WriteLine(exists ? "Элемент найден в очереди." : "Элемент не найден.");
        }
    }
    class TestCollections
    {
        public Stack<Student> Col_Student { get; set; }
        public Stack<string> Col_String { get; set; }

        public Dictionary<Person, Student> Col_DictPerson { get; set; }

        public Dictionary<string, Student> Col_DictString { get; set; }

        public TestCollections()
        {
            Col_Student = new Stack<Student>();
            Col_String = new Stack<string>();
            Col_DictPerson = new Dictionary<Person, Student>();
            Col_DictString = new Dictionary<string, Student>();
            GenerateData(1000);
        }

        private void GenerateData(int count)
        {
            Random rnd = new Random();
            string[] names = { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Васильев" };

            for (int i = 0; i < count; i++)
            {
                string name = names[rnd.Next(names.Length)] + "_" + i;
                int age = rnd.Next(18, 25);
                int group = rnd.Next(1, 10);
                double rating = Math.Round(rnd.NextDouble() * 5, 1);
                Student st = new Student(name, age, group, rating);
                Col_Student.Push(st);
                Col_String.Push(st.ToString());
                Col_DictPerson.Add(st.BasePerson, st);
                Col_DictString.Add(st.ToString(), st);
            }
        }

        public void AddElement(Student st)
        {
            Col_Student.Push(st);
            Col_String.Push(st.ToString());
            Col_DictPerson.Add(st.BasePerson, st);
            Col_DictString.Add(st.ToString(), st);
        }

        public void RemoveElement()
        {
            if (Col_Student.Count > 0)
            {
                Student st = Col_Student.Pop();
                Col_String.Pop();
                Col_DictPerson.Remove(st.BasePerson);
                Col_DictString.Remove(st.ToString());
            }
        }

        public void RunBenchmarks()
        {
            Console.WriteLine("\n=== ЗАДАНИЕ 3. Бенчмарк коллекций ===");
            var arr = Col_Student.ToArray();
            Student lastAdded = arr[0];
            Student middleAdded = arr[arr.Length / 2];
            Student firstAdded = arr[arr.Length - 1];
            Student nonExistent = new Student("Несуществующий_999", 99, 99, 99.9);
            Student lastCopy = new Student(lastAdded.Name, lastAdded.Age, lastAdded.Group, lastAdded.Rating);
            Student middleCopy = new Student(middleAdded.Name, middleAdded.Age, middleAdded.Group, middleAdded.Rating);
            Student firstCopy = new Student(firstAdded.Name, firstAdded.Age, firstAdded.Group, firstAdded.Rating);
            Student nonExistCopy = new Student(nonExistent.Name, nonExistent.Age, nonExistent.Group, nonExistent.Rating);
            string[] searchNames = { "Последний добавленный", "Центральный", "Первый добавленный", "Несуществующий" };
            Student[] searchObjects = { lastCopy, middleCopy, firstCopy, nonExistCopy };

            Console.WriteLine("Время поиска (в тиках Stopwatch):");
            Console.WriteLine("---------------------------------------------------------");
            Console.WriteLine($"{"Элемент",-25} | {"Stack<Student>",-15} | {"Stack<string>",-15} | {"Dict<Person,St>",-18} | {"Dict<string,St>",-18} | {"Dict ContainsVal",-18}");
            Console.WriteLine("---------------------------------------------------------");
            for (int i = 0; i < 4; i++)
            {
                Student st = searchObjects[i];
                string str = st.ToString();
                Person pers = st.BasePerson;

                long t1 = Measure(() => Col_Student.Contains(st));
                long t2 = Measure(() => Col_String.Contains(str));
                long t3 = Measure(() => Col_DictPerson.ContainsKey(pers));
                long t4 = Measure(() => Col_DictString.ContainsKey(str));
                long t5 = Measure(() => Col_DictPerson.ContainsValue(st));

                Console.WriteLine($"{searchNames[i],-25} | {t1,-15} | {t2,-15} | {t3,-18} | {t4,-18} | {t5,-18}");
            }
            Console.WriteLine("---------------------------------------------------------");
        }

        private long Measure(Action action)
        {
            action(); 
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 10000; i++)
            {
                action();
            }
            sw.Stop();
            return sw.ElapsedTicks;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Практическая работа №11. Коллекции. Вариант 5.");
            Task1_Hashtable task1 = new Task1_Hashtable();
            task1.Run();
            Task2_Queue task2 = new Task2_Queue();
            task2.Run();
            TestCollections testCols = new TestCollections();
            testCols.RunBenchmarks();
            Console.WriteLine("\n=== АНАЛИЗ ПОЛУЧЕННЫХ РЕЗУЛЬТАТОВ ===");
            Console.WriteLine("1. Stack<T> и Stack<string> (Contains):");
            Console.WriteLine("   Обе коллекции показывают линейное время поиска O(N).");
            Console.WriteLine("   Stack не имеет индексации, поэтому метод Contains перебирает");
            Console.WriteLine("   все элементы от вершины до дна. Разница между Student и string");
            Console.WriteLine("   минимальна и зависит от скорости сравнения строк vs переопределенного Equals.");
            Console.WriteLine("\n2. Dictionary<K,V> (ContainsKey):");
            Console.WriteLine("   Демонстрирует константное время поиска O(1).");
            Console.WriteLine("   Словарь использует хеш-таблицу. Хеш от ключа (Person или string)");
            Console.WriteLine("   мгновенно вычисляет индекс корзины, поэтому поиск не зависит от");
            Console.WriteLine("   размера коллекции (1000 элементов ищутся так же быстро, как и 10).");
            Console.WriteLine("   Это САМАЯ БЫСТРОДЕЙСТВУЮЩАЯ операция в бенчмарке.");
            Console.WriteLine("\n3. Dictionary<K,V> (ContainsValue):");
            Console.WriteLine("   Показывает линейное время поиска O(N), сопоставимое со Stack.");
            Console.WriteLine("   Значения в словаре не хешируются, поэтому для поиска значения");
            Console.WriteLine("   происходит полный перебор всех пар ключ-значение.");
            Console.WriteLine("\nВЫВОД: Для быстрого поиска по уникальному идентификатору (ключу)");
            Console.WriteLine("необходимо использовать Dictionary (хеш-таблицу). Линейные структуры");
            Console.WriteLine("вроде Stack или Queue подходят только для последовательного доступа.");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}