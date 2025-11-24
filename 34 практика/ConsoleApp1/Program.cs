using System;
using System.Linq;

class Program
{
    static string connectionString = "Server=DESKTOP-JMIMQ44;Database=322222_Students;Integrated Security=True;";
    static void Main()
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Clear();
        using (var context = new StudentsContext(connectionString))
        {
            while (true)
            {
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1. Добавление данных");
                Console.WriteLine("2. Изменение данных");
                Console.WriteLine("3. Удаление данных");
                Console.WriteLine("4. Выход");
                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddData(context);
                        break;
                    case "2":
                        UpdateData(context);
                        break;
                    case "3":
                        DeleteData(context);
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }
    }
    static void AddData(StudentsContext context)
    {
        var student = new Student();
        Console.Write("Введите ID: ");
        student.STUDENT_ID = int.Parse(Console.ReadLine());
        Console.Write("Введите фамилию: ");
        student.SURNAME = Console.ReadLine();
        Console.Write("Введите имя: ");
        student.NAME = Console.ReadLine();
        Console.Write("Введите стипендию: ");
        student.STIPEND = int.Parse(Console.ReadLine());
        Console.Write("Введите курс: ");
        student.KURS = int.Parse(Console.ReadLine());
        Console.Write("Введите город: ");
        student.CITY = Console.ReadLine();
        Console.Write("Введите дату рождения (yyyy-mm-dd): ");
        student.BIRTHDAY = DateTime.Parse(Console.ReadLine());
        Console.Write("Введите ID университета: ");
        student.UNIV_ID = int.Parse(Console.ReadLine());
        context.Students.InsertOnSubmit(student);
        context.SubmitChanges();
        Console.WriteLine("Данные добавлены.");
    }
    static void UpdateData(StudentsContext context)
    {
        Console.Write("Введите ID студента для изменения: ");
        int studentId = int.Parse(Console.ReadLine());
        var student = context.Students.SingleOrDefault(s => s.STUDENT_ID == studentId);
        if (student != null)
        {
            Console.Write("Введите новую стипендию: ");
            student.STIPEND = int.Parse(Console.ReadLine());
            context.SubmitChanges();
            Console.WriteLine("Данные обновлены.");
        }
        else
        {
            Console.WriteLine("Студент не найден.");
        }
    }
    static void DeleteData(StudentsContext context)
    {
        Console.Write("Введите ID студента для удаления: ");
        int studentId = int.Parse(Console.ReadLine());
        var student = context.Students.SingleOrDefault(s => s.STUDENT_ID == studentId);
        if (student != null)
        {
            context.Students.DeleteOnSubmit(student);
            context.SubmitChanges();
            Console.WriteLine("Данные удалены.");
        }
        else
        {
            Console.WriteLine("Студент не найден.");
        }
    }
}