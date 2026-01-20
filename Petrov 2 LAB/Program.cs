using System;

namespace YoungPersonHierarchy
{
    // Базовый класс: Молодой Человек
    class YoungPerson
    {
        // свойства
        protected string Name;
        protected int Age;

        // Конструктор
        public YoungPerson(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // метод Показать() – выводит данные объекта на экран
        public virtual void Show()
        {
            Console.WriteLine("Молодой человек:");
            Console.WriteLine($"  Имя: {Name}");
            Console.WriteLine($"  Возраст: {Age}");
        }
    }

    // Производный класс: Студент
    class Student : YoungPerson
    {
        // свойства
        private string College;
        private int Course;

        // Конструктор
        public Student(string name, int age, string college, int course)
            : base(name, age)
        {
            College = college;
            Course = course;
        }

        // метод Показать() – выводит данные объекта на экран
        public override void Show()
        {
            Console.WriteLine("Студент:");
            Console.WriteLine($"  Имя: {Name}");
            Console.WriteLine($"  Возраст: {Age}");
            Console.WriteLine($"  Колледж: {College}");
            Console.WriteLine($"  Курс: {Course}");
        }
    }

    // Производный класс: Рабочий
    class Worker : YoungPerson
    {
        // свойства
        private string Workplace;

        // Конструктор
        public Worker(string name, int age, string workplace)
            : base(name, age)
        {
            Workplace = workplace;
        }

        // метод Показать() – выводит данные объекта на экран
        public override void Show()
        {
            Console.WriteLine("Рабочий:");
            Console.WriteLine($"  Имя: {Name}");
            Console.WriteLine($"  Возраст: {Age}");
            Console.WriteLine($"  Место работы: {Workplace}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Демонстрация классов: Молодой человек, Студент, Рабочий ===\n");

            // Создание объекта базового класса
            YoungPerson person = new YoungPerson("Иван", 20);
            Console.WriteLine("1. Объект базового класса:");
            person.Show();
            Console.WriteLine();

            // Создание объекта производного класса Студент
            Student student = new Student("Анна", 19, "Технический колледж", 2);
            Console.WriteLine("2. Объект класса Студент:");
            student.Show();
            Console.WriteLine();

            // Создание объекта производного класса Рабочий
            Worker worker = new Worker("Петр", 22, "Завод 'Машиностроитель'");
            Console.WriteLine("3. Объект класса Рабочий:");
            worker.Show();
            Console.WriteLine();

            // Демонстрация полиморфизма через массив базового класса
            Console.WriteLine("4. Демонстрация полиморфизма:");
            YoungPerson[] people = new YoungPerson[3];

            people[0] = new YoungPerson("Мария", 21);
            people[1] = new Student("Дмитрий", 20, "Экономический колледж", 3);
            people[2] = new Worker("Сергей", 23, "Строительная компания 'Мост'");

            foreach (var personObj in people)
            {
                personObj.Show();
                Console.WriteLine();
            }

            // Дополнительный пример с вводом данных от пользователя
            Console.WriteLine("\n5. Создание объектов с вводом данных:");

            Console.Write("Введите имя молодого человека: ");
            string name = Console.ReadLine();
            Console.Write("Введите возраст: ");
            int age = int.Parse(Console.ReadLine());

            YoungPerson userPerson = new YoungPerson(name, age);
            userPerson.Show();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}