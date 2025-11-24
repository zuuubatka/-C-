using System;
using System.Data.SqlClient;

class Program
{
    static string connectionString = "Server=DESKTOP-JMIMQ44;Database=322222_Students;Integrated Security=True;";
    static void Main()
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Clear();
        while (true)
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Заполнение данными по умолчанию");
            Console.WriteLine("2. Добавление данных");
            Console.WriteLine("3. Изменение данных");
            Console.WriteLine("4. Удаление данных");
            Console.WriteLine("5. Выход");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    FillDefaultData();
                    break;
                case "2":
                    AddData();
                    break;
                case "3":
                    UpdateData();
                    break;
                case "4":
                    DeleteData();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }
    }
    static void FillDefaultData()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "INSERT INTO Student (STUDENT_ID, SURNAME, NAME, STIPEND, KURS, CITY, BIRTHDAY, UNIV_ID) VALUES ('120','Иванов', 'Иван', 1000, 1, 'Москва', GETDATE(), 10);";
            SqlCommand command = new SqlCommand(query, connection);
            connection.Open();
            command.ExecuteNonQuery();
            Console.WriteLine("Данные по умолчанию добавлены.");
        }
    }
    static void AddData()
    {
        Console.Write("Введите ID: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Введите фамилию: ");
        string surname = Console.ReadLine();
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();
        Console.Write("Введите стипендию: ");
        int stipend = int.Parse(Console.ReadLine());
        Console.Write("Введите курс: ");
        int kurs = int.Parse(Console.ReadLine());
        Console.Write("Введите город: ");
        string city = Console.ReadLine();
        Console.Write("Введите дату рождения (yyyy-mm-dd): ");
        DateTime birthday = DateTime.Parse(Console.ReadLine());
        Console.Write("Введите ID университета: ");
        int univId = int.Parse(Console.ReadLine());
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "INSERT INTO Student (STUDENT_ID, SURNAME, NAME, STIPEND, KURS, CITY, BIRTHDAY, UNIV_ID) VALUES (@STUDENT_ID, @SURNAME, @NAME, @STIPEND, @KURS, @CITY, @BIRTHDAY, @UNIV_ID);";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@STUDENT_ID", id);
            command.Parameters.AddWithValue("@SURNAME", surname);
            command.Parameters.AddWithValue("@NAME", name);
            command.Parameters.AddWithValue("@STIPEND", stipend);
            command.Parameters.AddWithValue("@KURS", kurs);
            command.Parameters.AddWithValue("@CITY", city);
            command.Parameters.AddWithValue("@BIRTHDAY", birthday);
            command.Parameters.AddWithValue("@UNIV_ID", univId);

            connection.Open();
            command.ExecuteNonQuery();
            Console.WriteLine("Данные добавлены.");
        }
    }
    static void UpdateData()
    {
        Console.Write("Введите ID студента для изменения: ");
        int studentId = int.Parse(Console.ReadLine());
        Console.Write("Введите новую стипендию: ");
        int newStipend = int.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "UPDATE Student SET STIPEND = @STIPEND WHERE STUDENT_ID = @STUDENT_ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@STIPEND", newStipend);
            command.Parameters.AddWithValue("@STUDENT_ID", studentId);

            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine(rowsAffected > 0 ? "Данные обновлены." : "Студент не найден.");
        }
    }
    static void DeleteData()
    {
        Console.Write("Введите ID студента для удаления: ");
        int studentId = int.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "DELETE FROM Student WHERE STUDENT_ID = @STUDENT_ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@STUDENT_ID", studentId);

            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine(rowsAffected > 0 ? "Данные удалены." : "Студент не найден.");
        }
    }
}