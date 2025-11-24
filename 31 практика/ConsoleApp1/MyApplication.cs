using System;
using System.Data;

public class MyApplication
{
    private MyDataBase1 database;

    public MyApplication()
    {
        database = new MyDataBase1();
    }
    public void ShowMenu()
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Clear();
        while (true)
        {
            Console.WriteLine("1. Вставить самолет");
            Console.WriteLine("2. Выбрать самолеты");
            Console.WriteLine("3. Выход");
            Console.Write("Выберите опцию: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    InsertAirplane();
                    break;
                case "2":
                    SelectAirplanes();
                    break;
                case "3":
                    database.Disconnect();
                    return;
                default:
                    Console.WriteLine("Некорректный выбор. Попробуйте еще раз.");
                    break;
            }
        }
    }
    private void InsertAirplane()
    {
        Console.Write("Серийный номер: ");
        int serialNumber = int.Parse(Console.ReadLine());
        Console.Write("Марка - модель: ");
        string model = Console.ReadLine();
        Console.Write("Год выпуска: ");
        int year = int.Parse(Console.ReadLine());
        Console.Write("Признак: ");
        string type = Console.ReadLine();
        Console.Write("Время налета (часы): ");
        int flightHours = int.Parse(Console.ReadLine());
        database.InsertAirplane(serialNumber, model, year, type, flightHours);
        Console.WriteLine("Самолет успешно добавлен.");
    }
    private void SelectAirplanes()
    {
        var airplanes = database.SelectAirplanes();
        foreach (DataRow row in airplanes.Rows)
        {
            Console.WriteLine($"{row["SerialNumber"]}, {row["Model"]}, {row["Year"]}, {row["Type"]}, {row["FlightHours"]}");
        }
    }
}