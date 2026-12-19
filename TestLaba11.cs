using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PracticalWork10; // Замените на namespace вашего проекта

namespace PracticalWork10.Tests
{
    [TestClass]
    public class TestClassTests
    {
        // ================= ТЕСТЫ ДЛЯ КЛАССА ТЕСТ =================
        [TestMethod]
        public void Test_DefaultConstructor_ShouldSetDefaultValues()
        {
            var t = new Тест();
            Assert.AreEqual("Без названия", t.Name);
            Assert.AreEqual("Неизвестный предмет", t.Subject);
            Assert.AreEqual(100, t.MaxScore);
            Assert.AreEqual(10, t.Questions);
            Assert.AreEqual(30, t.TimeLimit);
        }

        [TestMethod]
        public void Test_ParameterizedConstructor_ShouldAssignValues()
        {
            var ids = new int[] { 101, 102 };
            var t = new Тест("КР", "Математика", new DateTime(2024, 5, 1), 50, ids, 20, 45);
            Assert.AreEqual("КР", t.Name);
            Assert.AreEqual("Математика", t.Subject);
            Assert.AreEqual(50, t.MaxScore);
            Assert.AreEqual(20, t.Questions);
            Assert.AreEqual(45, t.TimeLimit);
        }

        [TestMethod]
        public void Test_CopyConstructor_ShouldCreateIndependentCopy()
        {
            var ids = new int[] { 1, 2, 3 };
            var original = new Тест("Т1", "Физика", new DateTime(2023, 1, 1), 80, ids, 15, 60);
            var copy = new Тест(original);
            
            Assert.AreEqual(original.Name, copy.Name);
            Assert.AreEqual(original.Questions, copy.Questions);
            // Изменяем оригинал - копия не должна измениться
            original.Questions = 99;
            Assert.AreEqual(15, copy.Questions);
        }

        [TestMethod]
        public void Test_Properties_Validation_ShouldRejectInvalidValues()
        {
            var t = new Тест();
            t.Name = null;
            Assert.AreEqual("Без названия", t.Name);
            
            t.Subject = "";
            Assert.AreEqual("Неизвестный предмет", t.Subject);
            
            t.MaxScore = -5;
            Assert.AreEqual(100, t.MaxScore);
            
            t.Questions = 0;
            Assert.AreEqual(10, t.Questions);
            
            t.TimeLimit = -10;
            Assert.AreEqual(30, t.TimeLimit);
        }

        [TestMethod]
        public void Test_Date_Validation_ShouldRejectFutureDate()
        {
            var t = new Тест();
            DateTime future = DateTime.Now.AddDays(10);
            t.Date = future;
            // Должна установиться текущая дата (или близкая к ней)
            Assert.IsTrue(t.Date <= DateTime.Now);
        }

        [TestMethod]
        public void Test_RandomInit_ShouldPopulateFields()
        {
            var t = new Тест();
            t.RandomInit();
            Assert.AreNotEqual("Без названия", t.Name);
            Assert.IsTrue(t.Questions >= 10 && t.Questions <= 50);
            Assert.IsTrue(t.TimeLimit >= 15 && t.TimeLimit <= 90);
        }

        [TestMethod]
        public void Test_Equals_SameValues_ShouldReturnTrue()
        {
            var t1 = new Тест("А", "Б", DateTime.Now, 50, null, 10, 30);
            var t2 = new Тест("А", "Б", DateTime.Now, 50, null, 10, 30);
            Assert.IsTrue(t1.Equals(t2));
        }

        [TestMethod]
        public void Test_Equals_DifferentValues_ShouldReturnFalse()
        {
            var t1 = new Тест("А", "Б", DateTime.Now, 50, null, 10, 30);
            var t2 = new Тест("А", "Б", DateTime.Now, 50, null, 20, 30);
            Assert.IsFalse(t1.Equals(t2));
        }

        [TestMethod]
        public void Test_Equals_Null_ShouldReturnFalse()
        {
            var t1 = new Тест();
            Assert.IsFalse(t1.Equals(null));
        }

        [TestMethod]
        public void Test_CompareTo_ShouldSortByName()
        {
            var t1 = new Тест(); t1.Name = "Б";
            var t2 = new Тест(); t2.Name = "А";
            Assert.IsTrue(t1.CompareTo(t2) > 0);
            Assert.IsTrue(t2.CompareTo(t1) < 0);
            Assert.AreEqual(0, t1.CompareTo(t1));
        }

        [TestMethod]
        public void Test_CompareTo_Null_ShouldReturnPositive()
        {
            var t = new Тест();
            Assert.IsTrue(t.CompareTo(null) > 0);
        }

        // ================= ТЕСТЫ ДЛЯ КЛАССА ЭКЗАМЕН =================
        [TestMethod]
        public void Exam_DefaultConstructor_ShouldSetDefaults()
        {
            var e = new Экзамен();
            Assert.AreEqual("Неизвестно", e.Examiner);
            Assert.IsTrue(e.IsOral);
        }

        [TestMethod]
        public void Exam_ParameterizedConstructor_ShouldAssignValues()
        {
            var e = new Экзамен("Э", "Предмет", DateTime.Now, 100, new int[0], "Иванов", false);
            Assert.AreEqual("Иванов", e.Examiner);
            Assert.IsFalse(e.IsOral);
        }

        [TestMethod]
        public void Exam_CopyConstructor_ShouldCopyFields()
        {
            var original = new Экзамен("Э", "П", DateTime.Now, 100, null, "Петров", true);
            var copy = new Экзамен(original);
            Assert.AreEqual("Петров", copy.Examiner);
            Assert.IsTrue(copy.IsOral);
        }

        [TestMethod]
        public void Exam_RandomInit_ShouldPopulateFields()
        {
            var e = new Экзамен();
            e.RandomInit();
            Assert.AreNotEqual("Неизвестно", e.Examiner);
        }

        [TestMethod]
        public void Exam_Equals_ShouldCompareExaminerAndIsOral()
        {
            var e1 = new Экзамен("Э", "П", DateTime.Now, 100, null, "А", true);
            var e2 = new Экзамен("Э", "П", DateTime.Now, 100, null, "А", true);
            var e3 = new Экзамен("Э", "П", DateTime.Now, 100, null, "Б", true);
            Assert.IsTrue(e1.Equals(e2));
            Assert.IsFalse(e1.Equals(e3));
        }

        // ================= ТЕСТЫ ДЛЯ КЛАССА ВЫПУСКНОЙ ЭКЗАМЕН =================
        [TestMethod]
        public void FinalExam_DefaultConstructor_ShouldSetDefaults()
        {
            var f = new ВыпускнойЭкзамен();
            Assert.IsFalse(f.IsState);
            Assert.AreEqual(3, f.CommissionSize);
        }

        [TestMethod]
        public void FinalExam_ParameterizedConstructor_ShouldAssignValues()
        {
            var f = new ВыпускнойЭкзамен("Ф", "П", DateTime.Now, 100, null, "И", true, true, 5);
            Assert.IsTrue(f.IsState);
            Assert.AreEqual(5, f.CommissionSize);
        }

        [TestMethod]
        public void FinalExam_CopyConstructor_ShouldCopyFields()
        {
            var original = new ВыпускнойЭкзамен("Ф", "П", DateTime.Now, 100, null, "И", true, true, 7);
            var copy = new ВыпускнойЭкзамен(original);
            Assert.IsTrue(copy.IsState);
            Assert.AreEqual(7, copy.CommissionSize);
        }

        [TestMethod]
        public void FinalExam_CommissionSize_Validation()
        {
            var f = new ВыпускнойЭкзамен();
            f.CommissionSize = 0;
            Assert.AreEqual(3, f.CommissionSize);
        }

        [TestMethod]
        public void FinalExam_Equals_ShouldCompareStateAndCommission()
        {
            var f1 = new ВыпускнойЭкзамен("Ф", "П", DateTime.Now, 100, null, "И", true, true, 5);
            var f2 = new ВыпускнойЭкзамен("Ф", "П", DateTime.Now, 100, null, "И", true, true, 5);
            var f3 = new ВыпускнойЭкзамен("Ф", "П", DateTime.Now, 100, null, "И", true, false, 5);
            Assert.IsTrue(f1.Equals(f2));
            Assert.IsFalse(f1.Equals(f3));
        }

        // ================= ТЕСТЫ ДЛЯ ДОМАШНЕГО ЗАДАНИЯ =================
        [TestMethod]
        public void Homework_Init_ShouldSetValues()
        {
            var hw = new ДомашнееЗадание();
            hw.Title = "ДЗ1";
            hw.Pages = 10;
            Assert.AreEqual("ДЗ1", hw.Title);
            Assert.AreEqual(10, hw.Pages);
        }

        [TestMethod]
        public void Homework_RandomInit_ShouldPopulateFields()
        {
            var hw = new ДомашнееЗадание();
            hw.RandomInit();
            Assert.IsNotNull(hw.Title);
            Assert.IsTrue(hw.Pages >= 5 && hw.Pages < 20);
        }

        // ================= ТЕСТЫ ДЛЯ IInit МАССИВА =================
        [TestMethod]
        public void IInit_Array_ShouldWorkWithAllTypes()
        {
            IInit[] arr = new IInit[]
            {
                new Тест(),
                new Экзамен(),
                new ВыпускнойЭкзамен(),
                new ДомашнееЗадание()
            };
            foreach (var item in arr)
            {
                item.RandomInit();
                Assert.IsNotNull(item);
            }
        }

        // ================= ТЕСТЫ ДЛЯ СОРТИРОВКИ И ПОИСКА =================
        [TestMethod]
        public void SortByMaxScore_ShouldSortCorrectly()
        {
            var arr = new Испытание[]
            {
                CreateTestWithScore(50),
                CreateTestWithScore(10),
                CreateTestWithScore(80)
            };
            Array.Sort(arr, new SortByMaxScore());
            Assert.AreEqual(10, arr[0].MaxScore);
            Assert.AreEqual(50, arr[1].MaxScore);
            Assert.AreEqual(80, arr[2].MaxScore);
        }

        [TestMethod]
        public void BinarySearch_ShouldFindElement()
        {
            var arr = new Испытание[]
            {
                CreateTestWithScore(10),
                CreateTestWithScore(50),
                CreateTestWithScore(80)
            };
            var search = new Тест();
            search.MaxScore = 50;
            int idx = Array.BinarySearch(arr, search, new SortByMaxScore());
            Assert.AreEqual(1, idx);
        }

        [TestMethod]
        public void BinarySearch_NotFound_ShouldReturnNegative()
        {
            var arr = new Испытание[]
            {
                CreateTestWithScore(10),
                CreateTestWithScore(50)
            };
            var search = new Тест();
            search.MaxScore = 99;
            int idx = Array.BinarySearch(arr, search, new SortByMaxScore());
            Assert.IsTrue(idx < 0);
        }

        // ================= ТЕСТЫ ДЛЯ КЛОНИРОВАНИЯ =================
        [TestMethod]
        public void ShallowCopy_ShouldShareReferenceForArray()
        {
            var original = new Тест();
            original.RandomInit();
            var shallow = (Тест)original.ShallowCopy();
            
            // Меняем массив в оригинале
            original.studentIds[0] = 999;
            // В поверхностной копии тоже должно измениться (общая ссылка)
            Assert.AreEqual(999, shallow.studentIds[0]);
        }

        [TestMethod]
        public void DeepClone_ShouldCreateIndependentCopy()
        {
            var original = new Тест();
            original.RandomInit();
            int originalFirstId = original.studentIds[0];
            
            var deep = (Тест)original.Clone();
            
            // Меняем оригинал
            original.studentIds[0] = 777;
            // В глубокой копии значение не должно измениться
            Assert.AreEqual(originalFirstId, deep.studentIds[0]);
        }

        [TestMethod]
        public void Clone_ShouldCopyAllFields()
        {
            var original = new Тест("Имя", "Предмет", new DateTime(2024, 1, 1), 75, new int[] {1,2}, 20, 40);
            var clone = (Тест)original.Clone();
            Assert.AreEqual(original.Name, clone.Name);
            Assert.AreEqual(original.Subject, clone.Subject);
            Assert.AreEqual(original.MaxScore, clone.MaxScore);
        }

        // ================= ТЕСТЫ ПОЛИМОРФИЗМА =================
        [TestMethod]
        public void Polymorphism_ArrayOfBaseType_ShouldCallOverriddenShow()
        {
            Испытание[] arr = new Испытание[]
            {
                new Тест(),
                new Экзамен(),
                new ВыпускнойЭкзамен()
            };
            // Просто проверяем, что метод Show не падает для всех типов
            foreach (var item in arr)
            {
                item.RandomInit();
                item.Show(); // Виртуальный вызов
                item.ShowBaseInfo(); // Невиртуальный вызов
            }
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void GetHashCode_SameObjects_ShouldReturnSameHash()
        {
            var t1 = new Тест("А", "Б", DateTime.Now, 50, null, 10, 30);
            var t2 = new Тест("А", "Б", DateTime.Now, 50, null, 10, 30);
            Assert.AreEqual(t1.GetHashCode(), t2.GetHashCode());
        }

        // Вспомогательный метод
        private Тест CreateTestWithScore(int score)
        {
            var t = new Тест();
            t.MaxScore = score;
            return t;
        }
    }
}