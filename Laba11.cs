using System;
using System.Collections;
using System.Collections.Generic;

namespace PracticalWork10
{
    interface IInit
    {
        void Init();
        void RandomInit();
    }
    abstract class Испытание : IInit, IComparable, ICloneable
    {
        protected string name;
        protected string subject;
        protected DateTime date;
        protected int maxScore;
        protected int[] studentIds; 
        public string Name
        {
            get => name;
            set => name = string.IsNullOrEmpty(value) ? "Без названия" : value;
        }

        public string Subject
        {
            get => subject;
            set => subject = string.IsNullOrEmpty(value) ? "Неизвестный предмет" : value;
        }

        public DateTime Date
        {
            get => date;
            set => date = value > DateTime.Now ? DateTime.Now : value;
        }

        public int MaxScore
        {
            get => maxScore;
            set => maxScore = value > 0 ? value : 100;
        }
        public Испытание()
        {
            name = "Без названия";
            subject = "Неизвестный предмет";
            date = DateTime.Now;
            maxScore = 100;
            studentIds = new int[] { 1, 2, 3 };
        }

        public Испытание(string name, string subject, DateTime date, int maxScore, int[] studentIds)
        {
            Name = name;
            Subject = subject;
            Date = date;
            MaxScore = maxScore;
            this.studentIds = studentIds != null ? (int[])studentIds.Clone() : new int[0];
        }
        public Испытание(Испытание other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            name = other.name;
            subject = other.subject;
            date = other.date;
            maxScore = other.maxScore;
            studentIds = other.studentIds != null ? (int[])other.studentIds.Clone() : new int[0];
        }
        public virtual void Show()
        {
            Console.WriteLine($"--- {GetType().Name} ---");
            Console.WriteLine($"Название: {name}, Предмет: {subject}");
            Console.WriteLine($"Дата: {date.ToShortDateString()}, Макс. балл: {maxScore}");
            Console.Write("ID студентов: ");
            if (studentIds != null) Console.WriteLine(string.Join(", ", studentIds));
            else Console.WriteLine("нет");
        }
        public void ShowBaseInfo() 
        {
            Console.WriteLine($"[Базовый метод] Название: {name}, Предмет: {subject}");
        }

        public virtual void Init() // п. 1.d
        {
            Console.WriteLine($"Ввод данных для {GetType().Name}:");
            Console.Write("Название: "); name = Console.ReadLine();
            Console.Write("Предмет: "); subject = Console.ReadLine();
            Console.Write("Макс. балл: "); maxScore = Convert.ToInt32(Console.ReadLine());
        }

        public virtual void RandomInit() // п. 1.e
        {
            Random rnd = new Random();
            string[] names = { "Контрольная", "Зачет", "Опрос", "Тестирование", "Коллоквиум" };
            string[] subjects = { "Математика", "Физика", "Информатика", "История", "Философия" };
            
            name = names[rnd.Next(names.Length)];
            subject = subjects[rnd.Next(subjects.Length)];
            date = DateTime.Now.AddDays(-rnd.Next(365));
            maxScore = rnd.Next(10, 101);
            
            int count = rnd.Next(2, 6);
            studentIds = new int[count];
            for (int i = 0; i < count; i++) studentIds[i] = rnd.Next(1000, 9999);
        }

        // п. 1.f
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Испытanie other = (Испытание)obj; // Примечание: в реальном коде лучше использовать базовый тип
            return name == other.name && subject == other.subject && maxScore == other.maxScore;
        }

        public override int GetHashCode() => HashCode.Combine(name, subject, maxScore);

        // Реализация IComparable (Часть 3, п. 2) - сортировка по названию
        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            Испытание other = obj as Испытание;
            if (other != null) return string.Compare(this.name, other.name, StringComparison.Ordinal);
            throw new ArgumentException("Объект не является Испытанием");
        }

        // Реализация ICloneable (Часть 3, п. 7) - Глубокое клонирование
        public virtual object Clone()
        {
            // Создаем новый объект и копируем массив (глубокое клонирование)
            int[] clonedIds = studentIds != null ? (int[])studentIds.Clone() : null;
            return new ИспытаниеКонкретное(name, subject, date, maxScore, clonedIds); 
            // Примечание: так как класс абстрактный, для демонстрации создадим простой конкретный класс ниже
        }

        // Поверхностное копирование (Часть 3, п. 7)
        public object ShallowCopy()
        {
            return this.MemberwiseClone();
        }
    }

    // Вспомогательный класс для корректной работы Clone() абстрактного базового класса
    class ИспытаниеКонкретное : Испытание
    {
        public ИспытаниеКонкретное(string name, string subject, DateTime date, int maxScore, int[] ids) 
            : base(name, subject, date, maxScore, ids) { }
    }

    // Производный класс 1
    class Тест : Испытание
    {
        protected int questions;
        protected int timeLimit;

        public int Questions
        {
            get => questions;
            set => questions = value > 0 ? value : 10;
        }

        public int TimeLimit
        {
            get => timeLimit;
            set => timeLimit = value > 0 ? value : 30;
        }

        public Тест() : base() { questions = 10; timeLimit = 30; }
        
        public Тест(string name, string subject, DateTime date, int maxScore, int[] ids, int questions, int timeLimit)
            : base(name, subject, date, maxScore, ids)
        {
            Questions = questions;
            TimeLimit = timeLimit;
        }

        public Тест(Тест other) : base(other)
        {
            questions = other.questions;
            timeLimit = other.timeLimit;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Вопросов: {questions}, Лимит времени: {timeLimit} мин.");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Random rnd = new Random();
            questions = rnd.Next(10, 51);
            timeLimit = rnd.Next(15, 91);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            Тест other = (Тест)obj;
            return questions == other.questions && timeLimit == other.timeLimit;
        }
    }

    // Производный класс 2
    class Экзамен : Испытание
    {
        protected string examiner;
        protected bool isOral;

        public string Examiner
        {
            get => examiner;
            set => examiner = string.IsNullOrEmpty(value) ? "Неизвестно" : value;
        }

        public bool IsOral
        {
            get => isOral;
            set => isOral = value;
        }

        public Экзамен() : base() { examiner = "Неизвестно"; isOral = true; }

        public Экзамен(string name, string subject, DateTime date, int maxScore, int[] ids, string examiner, bool isOral)
            : base(name, subject, date, maxScore, ids)
        {
            Examiner = examiner;
            IsOral = isOral;
        }

        public Экзамен(Экзамен other) : base(other)
        {
            examiner = other.examiner;
            isOral = other.isOral;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Экзаменатор: {examiner}, Форма: {(isOral ? "Устная" : "Письменная")}");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            string[] examiners = { "Иванов И.И.", "Петров П.П.", "Сидоров С.С.", "Кузнецов К.К." };
            Random rnd = new Random();
            examiner = examiners[rnd.Next(examiners.Length)];
            isOral = rnd.Next(2) == 0;
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            Экзамен other = (Экзамен)obj;
            return examiner == other.examiner && isOral == other.isOral;
        }
    }

    // Производный класс 3 (наследник Экзамена)
    class ВыпускнойЭкзамен : Экзамен
    {
        protected bool isState;
        protected int commissionSize;

        public bool IsState
        {
            get => isState;
            set => isState = value;
        }

        public int CommissionSize
        {
            get => commissionSize;
            set => commissionSize = value > 0 ? value : 3;
        }

        public ВыпускнойЭкзамен() : base() { isState = false; commissionSize = 3; }

        public ВыпускнойЭкзамен(string name, string subject, DateTime date, int maxScore, int[] ids, 
                                string examiner, bool isOral, bool isState, int commissionSize)
            : base(name, subject, date, maxScore, ids, examiner, isOral)
        {
            IsState = isState;
            CommissionSize = commissionSize;
        }

        public ВыпускнойЭкзамен(ВыпускнойЭкзамен other) : base(other)
        {
            isState = other.isState;
            commissionSize = other.commissionSize;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Государственный: {(isState ? "Да" : "Нет")}, Членов комиссии: {commissionSize}");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Random rnd = new Random();
            isState = rnd.Next(2) == 0;
            commissionSize = rnd.Next(3, 8);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            ВыпускнойЭкзамен other = (ВыпускнойЭкзамен)obj;
            return isState == other.isState && commissionSize == other.commissionSize;
        }
    }

    // Класс НЕ из иерархии, но реализующий IInit (Часть 3, п. 5)
    class ДомашнееЗадание : IInit
    {
        public string Title { get; set; }
        public int Pages { get; set; }

        public void Init()
        {
            Console.Write("Название ДЗ: "); Title = Console.ReadLine();
            Console.Write("Кол-во страниц: "); Pages = Convert.ToInt32(Console.ReadLine());
        }

        public void RandomInit()
        {
            Random rnd = new Random();
            Title = "ДЗ №" + rnd.Next(1, 10);
            Pages = rnd.Next(5, 20);
        }

        public void Show()
        {
            Console.WriteLine($"Домашнее задание: {Title}, Страниц: {Pages}");
        }
    }

    // Вспомогательный класс для сортировки по другому критерию (Часть 3, п. 3)
    class SortByMaxScore : IComparer
    {
        public int Compare(object x, object y)
        {
            Испытание a = x as Испытание;
            Испытание b = y as Испытание;
            if (a == null || b == null) throw new ArgumentException();
            return a.MaxScore.CompareTo(b.MaxScore);
        }
    }

    // =======================================================================
    // ГЛАВНАЯ ПРОГРАММА
    // =======================================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================ ЧАСТЬ 1. Создание иерархии классов ================");
            Part1_Demonstration();

            Console.WriteLine("\n================ ЧАСТЬ 2. Динамическая идентификация типов (RTTI) ================");
            Part2_Queries();

            Console.WriteLine("\n================ ЧАСТЬ 3. Абстрактные классы и интерфейсы ================");
            Part3_InterfacesAndCloning();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void Part1_Demonstration()
        {
            // п. 3: Массив объектов различных классов
            Испытание[] array = new Испытание[8];
            Random rnd = new Random();

            for (int i = 0; i < array.Length; i++)
            {
                int type = rnd.Next(3);
                if (type == 0) array[i] = new Тест();
                else if (type == 1) array[i] = new Экзамен();
                else array[i] = new ВыпускнойЭкзамен();
                
                array[i].RandomInit(); // п. 1.e
            }

            // п. 4: Просмотр с помощью виртуальных и невиртуальных функций
            Console.WriteLine("\nВызов виртуального метода Show() (полиморфизм):");
            foreach (var item in array)
            {
                item.Show(); // Вызывается переопределенная версия метода конкретного типа
                Console.WriteLine(new string('-', 30));
            }

            Console.WriteLine("\nВызов невиртуального метода ShowBaseInfo() (раннее связывание):");
            foreach (var item in array)
            {
                item.ShowBaseInfo(); // Всегда вызывается метод базового класса, так как он не virtual
            }
            Console.WriteLine("Разница: Виртуальный метод (Show) определяется динамически в рантайме по типу объекта. " +
                              "Невиртуальный (ShowBaseInfo) определяется статически в момент компиляции по типу ссылки.");
        }

        static void Part2_Queries()
        {
            // Создаем массив для запросов
            Испытание[] array = new Испытание[15];
            Random rnd = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                int type = rnd.Next(3);
                if (type == 0) array[i] = new Тест();
                else if (type == 1) array[i] = new Экзамен();
                else array[i] = new ВыпускнойЭкзамен();
                array[i].RandomInit();
            }

            // Запрос 1: Названия всех выпускных экзаменов (использование оператора is)
            Console.WriteLine("\n[Запрос 1] Названия всех выпускных экзаменов:");
            int countFinal = 0;
            foreach (var item in array)
            {
                if (item is ВыпускнойЭкзамен) // RTTI: оператор is
                {
                    Console.WriteLine($"- {item.Name} по предмету {item.Subject}");
                    countFinal++;
                }
            }
            Console.WriteLine($"Найдено: {countFinal}");

            // Запрос 2: Количество тестов с лимитом времени больше заданного (использование оператора as)
            Console.Write("\n[Запрос 2] Введите лимит времени для поиска тестов (мин): ");
            int timeLimitParam = Convert.ToInt32(Console.ReadLine());
            
            int countTests = 0;
            foreach (var item in array)
            {
                Тест t = item as Тест; // RTTI: оператор as
                if (t != null && t.TimeLimit > timeLimitParam)
                {
                    countTests++;
                }
            }
            Console.WriteLine($"Количество тестов с лимитом > {timeLimitParam} мин: {countTests}");

            // Запрос 3: Средний максимальный балл всех государственных выпускных экзаменов
            Console.WriteLine("\n[Запрос 3] Средний максимальный балл государственных выпускных экзаменов:");
            int sumScores = 0;
            int countState = 0;
            foreach (var item in array)
            {
                if (item is ВыпускнойЭкзамен finalExam) // Паттерн matching (аналог is + приведение)
                {
                    if (finalExam.IsState)
                    {
                        sumScores += finalExam.MaxScore;
                        countState++;
                    }
                }
            }
            double avg = countState > 0 ? (double)sumScores / countState : 0;
            Console.WriteLine($"Средний балл: {avg:F2} (подсчитано по {countState} экзаменам)");
        }

        static void Part3_InterfacesAndCloning()
        {
            // п. 5 и 6: Класс вне иерархии и массив интерфейса IInit
            IInit[] initArray = new IInit[5];
            initArray[0] = new Тест();
            initArray[1] = new Экзамен();
            initArray[2] = new ВыпускнойЭкзамен();
            initArray[3] = new ДомашнееЗадание(); // Класс не из иерархии
            initArray[4] = new Тест();

            Console.WriteLine("\n[п. 6] Демонстрация работы методов Init() и RandomInit() через интерфейс IInit:");
            foreach (var item in initArray)
            {
                item.RandomInit();
                if (item is Испытание ex) ex.Show();
                else if (item is ДомашнееЗадание dz) dz.Show();
            }

            // п. 2 и 3: Сортировка с использованием IComparable и IComparer
            Испытание[] sortArray = new Испытание[5];
            for(int i=0; i<5; i++) { sortArray[i] = new Тест(); sortArray[i].RandomInit(); }

            Console.WriteLine("\n[п. 2] Сортировка по названию (IComparable):");
            Array.Sort(sortArray); // Используется CompareTo из класса Испытание
            foreach (var item in sortArray) Console.WriteLine(item.Name);

            Console.WriteLine("\n[п. 3] Сортировка по макс. баллу (IComparer):");
            Array.Sort(sortArray, new SortByMaxScore());
            foreach (var item in sortArray) Console.WriteLine($"{item.Name} - {item.MaxScore} баллов");

            // п. 4: Бинарный поиск (массив должен быть отсортирован по тому же критерию)
            Console.Write("\n[п. 4] Бинарный поиск. Введите макс. балл для поиска: ");
            int searchScore = Convert.ToInt32(Console.ReadLine());
            
            // Создаем временный объект для поиска
            Тест searchObj = new Тест();
            searchObj.MaxScore = searchScore;
            
            int index = Array.BinarySearch(sortArray, searchObj, new SortByMaxScore());
            if (index >= 0)
                Console.WriteLine($"Элемент найден на индексе: {index} ({sortArray[index].Name})");
            else
                Console.WriteLine("Элемент не найден.");

            // п. 7: Клонирование (Глубокое vs Поверхностное)
            Console.WriteLine("\n[п. 7] Демонстрация клонирования:");
            Тест original = new Тест();
            original.RandomInit();
            original.studentIds[0] = 9999; // Изменяем массив в оригинале

            // Поверхностное копирование
            Тест shallow = (Тест)original.ShallowCopy();
            // Глубокое клонирование
            Тест deep = (Тест)original.Clone();

            Console.WriteLine("Изменяем массив ID в поверхностной копии...");
            shallow.studentIds[0] = 1111;

            Console.WriteLine($"Оригинал (ID[0]): {original.studentIds[0]}"); // Будет 1111, так как ссылка общая!
            Console.WriteLine($"Поверхностная копия (ID[0]): {shallow.studentIds[0]}"); // 1111
            Console.WriteLine($"Глубокая копия (ID[0]): {deep.studentIds[0]}"); // Будет 9999, так как массив скопирован!
        }
    }
}