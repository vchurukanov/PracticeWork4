using System;

namespace PracticeWork4.Task1
{
    // Клас Person — базовий (батьківський)
    class Person
    {
        public string Name { get; set; } // Ім'я
        public int Age { get; set; }     // Вік
        public string Role { get; set; } // Роль

        public Person(string N, string R, int A)
        {
            Name = N;
            Role = R;
            Age = A;
        }

        public string GetName() => Name;
    }

    // Вкладений клас StudentAssessment — для оцінок студента
    class StudentAssessment
    {
        double[] assessments = new double[10]; // 10 дисциплін

        // Метод для розрахунку середнього балу за модуль
        public double StRating(Random rand)
        {
            double rating = 0;
            Console.Write("Оцінки за модуль: ");

            for (int i = 0; i < 10; i++)
            {
                // Генеруємо оцінки від 56 до 100
                assessments[i] = rand.Next(56, 101);
                Console.Write(assessments[i] + (i < 9 ? ", " : ""));
                rating += assessments[i];
            }

            Console.WriteLine();
            return rating / assessments.Length; // середнє значення
        }
    }

    // Клас Student, що наслідує Person
    class Student : Person
    {
        public string Faculty { get; set; }
        public string Group { get; set; }
        public int Course { get; set; }

        // Конструктор з параметрами
        public Student(string N, string R, int A, string F, string G, int C)
            : base(N, R, A)
        {
            Faculty = F;
            Group = G;
            Course = C;
        }

        // Створюємо два модулі оцінювання
        StudentAssessment strating1 = new StudentAssessment();
        StudentAssessment strating2 = new StudentAssessment();

        // Метод для обчислення середнього рейтингу за семестр
        public void MyRating(Random rand)
        {
            Console.WriteLine($"\nСтудент: {Name}, група {Group}, курс {Course}");

            // Обчислення рейтингу за модулі
            double rating1 = strating1.StRating(rand);
            Console.WriteLine($"Середній бал за 1 модуль: {rating1:F2}");

            double rating2 = strating2.StRating(rand);
            Console.WriteLine($"Середній бал за 2 модуль: {rating2:F2}");

            // Середній рейтинг за семестр
            double avgRating = (rating1 + rating2) / 2;
            Console.WriteLine($"\nСередній рейтинг за семестр: {avgRating:F2}");

            // Аналіз результату
            if (avgRating >= 82)
                Console.WriteLine("Привіт відмінникам!");
            else if (avgRating <= 60)
                Console.WriteLine("Перездача! Треба краще вчитися!");
            else
                Console.WriteLine("Можна вчитися ще краще!");
        }
    }

    // Головний клас програми
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            // Створення екземпляра студента
            Student newSt = new Student("Іванов", "студент", 20, "КННІ", "К-01", 3);

            // Виклик методу обчислення рейтингу
            newSt.MyRating(rand);

            Console.ReadKey();
        }
    }
}

