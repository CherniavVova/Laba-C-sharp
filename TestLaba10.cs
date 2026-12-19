using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using PracticalWork11;
using Xunit;

namespace PracticalWork11.Tests
{
    // =========================================================================
    // ТЕСТЫ ДЛЯ КЛАССА Person
    // =========================================================================
    public class PersonTests
    {
        [Fact]
        public void Person_Constructor_ShouldInitializeProperties()
        {
            // Arrange & Act
            var person = new Person("Иванов", 20);

            // Assert
            Assert.Equal("Иванов", person.Name);
            Assert.Equal(20, person.Age);
        }

        [Fact]
        public void Person_ToString_ShouldReturnCorrectFormat()
        {
            // Arrange
            var person = new Person("Петров", 25);

            // Act
            var result = person.ToString();

            // Assert
            Assert.Equal("Петров, 25 лет", result);
        }

        [Fact]
        public void Person_Equals_SameValues_ShouldReturnTrue()
        {
            // Arrange
            var p1 = new Person("Иванов", 20);
            var p2 = new Person("Иванов", 20);

            // Act & Assert
            Assert.True(p1.Equals(p2));
            Assert.Equal(p1.GetHashCode(), p2.GetHashCode());
        }

        [Fact]
        public void Person_Equals_DifferentValues_ShouldReturnFalse()
        {
            // Arrange
            var p1 = new Person("Иванов", 20);
            var p2 = new Person("Петров", 20);
            var p3 = new Person("Иванов", 21);

            // Act & Assert
            Assert.False(p1.Equals(p2));
            Assert.False(p1.Equals(p3));
            Assert.False(p1.Equals(null));
            Assert.False(p1.Equals("строка"));
        }

        [Fact]
        public void Person_CompareTo_ShouldCompareByNameThenAge()
        {
            // Arrange
            var p1 = new Person("А", 20);
            var p2 = new Person("Б", 20);
            var p3 = new Person("А", 25);

            // Act & Assert
            Assert.True(p1.CompareTo(p2) < 0);
            Assert.True(p2.CompareTo(p1) > 0);
            Assert.True(p1.CompareTo(p3) < 0);
            Assert.Equal(0, p1.CompareTo(new Person("А", 20)));
            Assert.True(p1.CompareTo(null) > 0);
        }
    }

    // =========================================================================
    // ТЕСТЫ ДЛЯ КЛАССА Student
    // =========================================================================
    public class StudentTests
    {
        [Fact]
        public void Student_Constructor_ShouldInitializeAllProperties()
        {
            // Arrange & Act
            var student = new Student("Сидоров", 19, 101, 4.5);

            // Assert
            Assert.Equal("Сидоров", student.Name);
            Assert.Equal(19, student.Age);
            Assert.Equal(101, student.Group);
            Assert.Equal(4.5, student.Rating);
        }

        [Fact]
        public void Student_BasePerson_ShouldReturnBaseClassObject()
        {
            // Arrange
            var student = new Student("Сидоров", 19, 101, 4.5);

            // Act
            Person basePerson = student.BasePerson;

            // Assert
            Assert.NotNull(basePerson);
            Assert.Equal("Сидоров", basePerson.Name);
            Assert.Equal(19, basePerson.Age);
            Assert.IsType<Person>(basePerson);
        }

        [Fact]
        public void Student_ToString_ShouldContainAllInfo()
        {
            // Arrange
            var student = new Student("Сидоров", 19, 101, 4.5);

            // Act
            var result = student.ToString();

            // Assert
            Assert.Contains("Сидоров", result);
            Assert.Contains("19", result);
            Assert.Contains("101", result);
            Assert.Contains("4.5", result);
        }

        [Fact]
        public void Student_Equals_SameValues_ShouldReturnTrue()
        {
            // Arrange
            var s1 = new Student("Иванов", 20, 101, 4.5);
            var s2 = new Student("Иванов", 20, 101, 4.5);

            // Act & Assert
            Assert.True(s1.Equals(s2));
            Assert.Equal(s1.GetHashCode(), s2.GetHashCode());
        }

        [Fact]
        public void Student_Equals_DifferentValues_ShouldReturnFalse()
        {
            // Arrange
            var s1 = new Student("Иванов", 20, 101, 4.5);
            var s2 = new Student("Иванов", 20, 102, 4.5); // другая группа
            var s3 = new Student("Иванов", 20, 101, 4.0); // другой рейтинг

            // Act & Assert
            Assert.False(s1.Equals(s2));
            Assert.False(s1.Equals(s3));
            Assert.False(s1.Equals(null));
        }

        [Fact]
        public void Student_CompareTo_ShouldCompareCorrectly()
        {
            // Arrange
            var s1 = new Student("А", 20, 1, 4.0);
            var s2 = new Student("Б", 20, 1, 4.0);
            var s3 = new Student("А", 20, 2, 4.0);
            var s4 = new Student("А", 20, 1, 4.5);

            // Act & Assert
            Assert.True(s1.CompareTo(s2) < 0);
            Assert.True(s1.CompareTo(s3) < 0);
            Assert.True(s1.CompareTo(s4) < 0);
            Assert.Equal(0, s1.CompareTo(new Student("А", 20, 1, 4.0)));
            Assert.True(s1.CompareTo(null) > 0);
        }
    }

    // =========================================================================
    // ТЕСТЫ ДЛЯ Task1_Hashtable (через перенаправление Console)
    // =========================================================================
    public class Task1_HashtableTests
    {
        private void SimulateInput(string input)
        {
            var reader = new StringReader(input + Environment.NewLine);
            Console.SetIn(reader);
        }

        private string CaptureOutput(Action action)
        {
            var sw = new StringWriter();
            var original = Console.Out;
            Console.SetOut(sw);
            try
            {
                action();
            }
            finally
            {
                Console.SetOut(original);
            }
            return sw.ToString();
        }

        [Fact]
        public void Task1_AddAndQuery_ShouldWorkCorrectly()
        {
            // Имитируем: Добавить студента с рейтингом 4.5, затем Запрос 1, затем Выход
            var input = "1\nИванов\n20\n101\n4.5\n3\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            // Assert
            Assert.Contains("Количество студентов с рейтингом > 4.0: 1", output);
        }

        [Fact]
        public void Task1_RemoveElement_ShouldWork()
        {
            // Добавляем, удаляем по ключу ID_1, проверяем, затем выходим
            var input = "1\nПетров\n21\n102\n3.0\n2\nID_1\n5\nID_1\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Объект добавлен с ключом: ID_1", output);
            Assert.Contains("Элемент удален", output);
        }

        [Fact]
        public void Task1_Query2_PrintAll_ShouldListElements()
        {
            var input = "1\nСидоров\n22\n103\n4.8\n4\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Список всех элементов", output);
            Assert.Contains("Сидоров", output);
        }

        [Fact]
        public void Task1_Query3_SearchByKey_ShouldFind()
        {
            var input = "1\nПопов\n19\n104\n3.5\n5\nID_1\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Попов", output);
        }

        [Fact]
        public void Task1_Query3_SearchByKey_NotFound()
        {
            var input = "5\nID_999\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Элемент не найден", output);
        }

        [Fact]
        public void Task1_ForeachLoop_ShouldIterate()
        {
            var input = "1\nКузнецов\n20\n105\n4.2\n6\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Перебор foreach", output);
            Assert.Contains("Кузнецов", output);
        }

        [Fact]
        public void Task1_CloneCollection_ShouldClone()
        {
            var input = "1\nСмирнов\n23\n106\n3.8\n7\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Коллекция клонирована", output);
        }

        [Fact]
        public void Task1_SearchElement_ByName_ShouldFind()
        {
            var input = "1\nВасильев\n21\n107\n4.0\n8\nВасильев\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Найдено", output);
        }

        [Fact]
        public void Task1_RemoveNonExistentKey_ShouldShowMessage()
        {
            var input = "2\nID_999\n0";
            SimulateInput(input);

            var task = new Task1_Hashtable();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Ключ не найден", output);
        }
    }

    // =========================================================================
    // ТЕСТЫ ДЛЯ Task2_Queue
    // =========================================================================
    public class Task2_QueueTests
    {
        private void SimulateInput(string input)
        {
            var reader = new StringReader(input + Environment.NewLine);
            Console.SetIn(reader);
        }

        private string CaptureOutput(Action action)
        {
            var sw = new StringWriter();
            var original = Console.Out;
            Console.SetOut(sw);
            try
            {
                action();
            }
            finally
            {
                Console.SetOut(original);
            }
            return sw.ToString();
        }

        [Fact]
        public void Task2_AddAndQuery1_ShouldCountByGroup()
        {
            // Добавляем 2 студентов в группу 101, 1 в 102, считаем по группе 101
            var input = "1\nА\n20\n101\n4.0\n1\nБ\n21\n101\n4.5\n1\nВ\n22\n102\n3.5\n3\n101\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("В группе 101 находится 2 студентов", output);
        }

        [Fact]
        public void Task2_Dequeue_ShouldRemoveFromFront()
        {
            var input = "1\nПервый\n20\n101\n4.0\n1\nВторой\n21\n102\n4.5\n2\n4\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Удален из начала очереди", output);
            Assert.Contains("Первый", output);
        }

        [Fact]
        public void Task2_DequeueEmptyQueue_ShouldShowMessage()
        {
            var input = "2\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Очередь пуста", output);
        }

        [Fact]
        public void Task2_Query3_SearchByName_ShouldFind()
        {
            var input = "1\nТестовый\n20\n101\n4.0\n5\nТестовый\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Найдено", output);
            Assert.Contains("Тестовый", output);
        }

        [Fact]
        public void Task2_ForeachLoop_ShouldIterate()
        {
            var input = "1\nИтератор\n20\n101\n4.0\n6\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Перебор foreach", output);
            Assert.Contains("Итератор", output);
        }

        [Fact]
        public void Task2_CloneCollection_ShouldClone()
        {
            var input = "1\nКлон\n20\n101\n4.0\n7\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Очередь клонирована", output);
        }

        [Fact]
        public void Task2_SortCollection_ShouldSort()
        {
            var input = "1\nБ\n20\n101\n4.0\n1\nА\n21\n102\n4.5\n8\n4\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Очередь отсортирована", output);
        }

        [Fact]
        public void Task2_SearchElement_Contains_ShouldFind()
        {
            var input = "1\nНайдиМеня\n20\n101\n4.0\n9\nНайдиМеня\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Элемент найден в очереди", output);
        }

        [Fact]
        public void Task2_Query2_PrintAll_ShouldList()
        {
            var input = "1\nПечать\n20\n101\n4.0\n4\n0";
            SimulateInput(input);

            var task = new Task2_Queue();
            var output = CaptureOutput(() => task.Run());

            Assert.Contains("Очередь", output);
            Assert.Contains("Печать", output);
        }
    }

    // =========================================================================
    // ТЕСТЫ ДЛЯ TestCollections
    // =========================================================================
    public class TestCollectionsTests
    {
        [Fact]
        public void TestCollections_Constructor_ShouldInitializeAllCollections()
        {
            // Act
            var tc = new TestCollections();

            // Assert - все 4 коллекции должны содержать 1000 элементов
            Assert.Equal(1000, tc.Col_Student.Count);
            Assert.Equal(1000, tc.Col_String.Count);
            Assert.Equal(1000, tc.Col_DictPerson.Count);
            Assert.Equal(1000, tc.Col_DictString.Count);
        }

        [Fact]
        public void TestCollections_AddElement_ShouldIncreaseCount()
        {
            // Arrange
            var tc = new TestCollections();
            var newStudent = new Student("Новый", 20, 999, 5.0);

            // Act
            tc.AddElement(newStudent);

            // Assert
            Assert.Equal(1001, tc.Col_Student.Count);
            Assert.Equal(1001, tc.Col_String.Count);
            Assert.Equal(1001, tc.Col_DictPerson.Count);
            Assert.Equal(1001, tc.Col_DictString.Count);
        }

        [Fact]
        public void TestCollections_RemoveElement_ShouldDecreaseCount()
        {
            // Arrange
            var tc = new TestCollections();

            // Act
            tc.RemoveElement();

            // Assert
            Assert.Equal(999, tc.Col_Student.Count);
            Assert.Equal(999, tc.Col_String.Count);
            Assert.Equal(999, tc.Col_DictPerson.Count);
            Assert.Equal(999, tc.Col_DictString.Count);
        }

        [Fact]
        public void TestCollections_RemoveElement_EmptyCollection_ShouldNotThrow()
        {
            // Arrange
            var tc = new TestCollections();
            // Очищаем все коллекции через reflection или многократное удаление
            while (tc.Col_Student.Count > 0) tc.RemoveElement();

            // Act & Assert - не должно выбросить исключение
            var exception = Record.Exception(() => tc.RemoveElement());
            Assert.Null(exception);
        }

        [Fact]
        public void TestCollections_DataConsistency_StudentAndStringMatch()
        {
            // Arrange
            var tc = new TestCollections();

            // Act - получаем первый элемент из стека (последний добавленный)
            var student = tc.Col_Student.Peek();
            var str = tc.Col_String.Peek();

            // Assert - строковое представление должно совпадать
            Assert.Equal(student.ToString(), str);
        }

        [Fact]
        public void TestCollections_DataConsistency_DictionaryKeysMatch()
        {
            // Arrange
            var tc = new TestCollections();

            // Act
            var firstStudent = tc.Col_Student.First();
            var firstString = tc.Col_String.First();

            // Assert - словари должны содержать соответствующие ключи
            Assert.True(tc.Col_DictPerson.ContainsKey(firstStudent.BasePerson));
            Assert.True(tc.Col_DictString.ContainsKey(firstString));
        }

        [Fact]
        public void TestCollections_RunBenchmarks_ShouldExecuteWithoutException()
        {
            // Arrange
            var tc = new TestCollections();
            var sw = new StringWriter();
            var original = Console.Out;
            Console.SetOut(sw);

            try
            {
                // Act
                var exception = Record.Exception(() => tc.RunBenchmarks());

                // Assert
                Assert.Null(exception);
                var output = sw.ToString();
                Assert.Contains("Бенчмарк коллекций", output);
                Assert.Contains("Stack<Student>", output);
                Assert.Contains("Dict<Person,St>", output);
            }
            finally
            {
                Console.SetOut(original);
            }
        }

        [Fact]
        public void TestCollections_DictionaryLookup_ShouldBeFast()
        {
            // Arrange
            var tc = new TestCollections();
            var student = tc.Col_Student.First();

            // Act - поиск по ключу в Dictionary должен быть O(1)
            var found = tc.Col_DictPerson.ContainsKey(student.BasePerson);

            // Assert
            Assert.True(found);
        }

        [Fact]
        public void TestCollections_StackContains_ShouldFindElement()
        {
            // Arrange
            var tc = new TestCollections();
            var student = tc.Col_Student.First();

            // Act
            var found = tc.Col_Student.Contains(student);

            // Assert
            Assert.True(found);
        }

        [Fact]
        public void TestCollections_ContainsValue_ShouldWork()
        {
            // Arrange
            var tc = new TestCollections();
            var student = tc.Col_Student.First();

            // Act
            var found = tc.Col_DictPerson.ContainsValue(student);

            // Assert
            Assert.True(found);
        }
    }

    // =========================================================================
    // ИНТЕГРАЦИОННЫЕ ТЕСТЫ
    // =========================================================================
    public class IntegrationTests
    {
        [Fact]
        public void Person_InheritanceChain_ShouldWork()
        {
            // Arrange
            Student student = new Student("Тест", 20, 101, 4.5);
            Person person = student; // полиморфизм

            // Act & Assert
            Assert.IsType<Student>(person);
            Assert.IsAssignableFrom<Person>(person);
        }

        [Fact]
        public void IComparable_Interface_ShouldWorkForCollections()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student("Б", 20, 1, 4.0),
                new Student("А", 20, 1, 4.0),
                new Student("А", 20, 1, 5.0)
            };

            // Act
            students.Sort();

            // Assert
            Assert.Equal("А", students[0].Name);
            Assert.Equal(4.0, students[0].Rating);
            Assert.Equal("А", students[1].Name);
            Assert.Equal(5.0, students[1].Rating);
            Assert.Equal("Б", students[2].Name);
        }

        [Fact]
        public void Hashtable_AsICollection_ShouldWork()
        {
            // Arrange
            var ht = new Hashtable();
            ht.Add("key1", new Student("Тест", 20, 101, 4.0));

            // Act & Assert
            Assert.True(ht.Contains("key1"));
            Assert.False(ht.Contains("key2"));
            Assert.Equal(1, ht.Count);
        }

        [Fact]
        public void Queue_Generic_ShouldMaintainOrder()
        {
            // Arrange
            var queue = new Queue<Student>();
            queue.Enqueue(new Student("Первый", 20, 1, 4.0));
            queue.Enqueue(new Student("Второй", 21, 2, 4.5));

            // Act
            var first = queue.Dequeue();
            var second = queue.Dequeue();

            // Assert
            Assert.Equal("Первый", first.Name);
            Assert.Equal("Второй", second.Name);
        }
    }
}