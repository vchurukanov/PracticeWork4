using System;

namespace PracticeWork4.Task2
{
    class Faculty
    {
        public string Name { get; set; }

        // Вкладений клас кафедри
        public class Department
        {
            public string DeptName { get; set; }
            public int TeacherCount { get; set; }
            private string[] disciplines;

            // Індексатор для дисциплін
            public string this[int index]
            {
                get { return disciplines[index]; }
                set { disciplines[index] = value; }
            }

            public Department(int disciplineCount)
            {
                disciplines = new string[disciplineCount];
            }

            public void SetDeptName(string name)
            {
                DeptName = name;
            }

            public void SetTeacherCount(int count)
            {
                TeacherCount = count;
            }

            public void PrintDisciplines()
            {
                Console.WriteLine($"  Дисципліни кафедри {DeptName}:");
                for (int i = 0; i < disciplines.Length; i++)
                    Console.WriteLine($"    {i + 1}. {disciplines[i]}");
            }
        }

        // Два екземпляри кафедри
        public Department Dept1 { get; set; }
        public Department Dept2 { get; set; }

        public Faculty(string name, int dept1DiscCount, int dept2DiscCount)
        {
            Name = name;
            Dept1 = new Department(dept1DiscCount);
            Dept2 = new Department(dept2DiscCount);
        }

        // Метод для виклику методів кафедри
        public void PrintFacultyInfo()
        {
            Console.WriteLine($"Факультет: {Name}");
            Console.WriteLine($"Кафедра: {Dept1.DeptName}, {Dept1.TeacherCount} викладачів");
            Dept1.PrintDisciplines();
            Console.WriteLine($"Кафедра: {Dept2.DeptName}, {Dept2.TeacherCount} викладачів");
            Dept2.PrintDisciplines();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Створюємо факультет з двома кафедрами
            Faculty faculty = new Faculty("Комп.наук", 3, 2);

            // Налаштовуємо кафедри
            faculty.Dept1.SetDeptName("Комп.наук та ІПЗ");
            faculty.Dept1.SetTeacherCount(10);
            faculty.Dept1[0] = "Програмування";
            faculty.Dept1[1] = "Математика";
            faculty.Dept1[2] = "Алгоритми";

            faculty.Dept2.SetDeptName("ВМ");
            faculty.Dept2.SetTeacherCount(5);
            faculty.Dept2[0] = "Фізика";
            faculty.Dept2[1] = "Комп’ютерна графіка";

            // Виводимо інформацію
            faculty.PrintFacultyInfo();

            Console.ReadKey();
        }
    }
}

