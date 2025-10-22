using System;

namespace PracticeWork4.Task3
{
    public partial class Faculty
    {
        public partial class Department
        {
            // Властивості кафедри
            public string DeptName { get; set; }
            public int TeacherCount { get; set; }

            private string[] disciplines;

            // Методи для налаштування кафедри
            public void SetDeptName(string name) => DeptName = name;
            public void SetTeacherCount(int count) => TeacherCount = count;

            // Індексатор для дисциплін
            public string this[int index]
            {
                get { return disciplines[index]; }
                set { disciplines[index] = value; }
            }

            public void PrintDisciplines()
            {
                Console.WriteLine($"  Дисципліни кафедри {DeptName}:");
                for (int i = 0; i < disciplines.Length; i++)
                    Console.WriteLine($"    {i + 1}. {disciplines[i]}");
            }
        }
    }
}
