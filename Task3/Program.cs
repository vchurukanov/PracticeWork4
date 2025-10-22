using System;

namespace PracticeWork4.Task3
{
    class Program
    {
        static void Main(string[] args)
        {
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
