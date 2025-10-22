using System;

namespace PracticeWork4.Task3
{
    partial class Faculty
    {
        public string Name { get; set; }

        // Два екземпляри кафедр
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

        // Вкладений клас кафедри як partial
        public partial class Department
        {
            // Конструктор
            public Department(int disciplineCount)
            {
                disciplines = new string[disciplineCount];
            }
        }
    }
}
