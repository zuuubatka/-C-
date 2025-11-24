using System;
using System.Data;
using System.Data.OleDb;

public class MyDataBase
{
    private OleDbConnection connection;
    private const string ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Database1.accdb;";

    public MyDataBase()
    {
        Connect();
    }

    private void Connect()
    {
        connection = new OleDbConnection(ConnectionString);
        connection.Open();
    }

    public void Disconnect()
    {
        if (connection != null && connection.State == ConnectionState.Open)
        {
            connection.Close();
        }
    }

    public void InsertAirplane(int serialNumber, string model, int year, char type, int flightHours)
    {
        string query = "INSERT INTO Airplane (SerialNumber, Model, Year, Type, FlightHours) VALUES (serialNumber, model, year, type, flightHours)";
        using (OleDbCommand command = new OleDbCommand(query, connection))
        {
            command.Parameters.AddWithValue("serialNumber", serialNumber);
            command.Parameters.AddWithValue("model", model);
            command.Parameters.AddWithValue("year", year);
            command.Parameters.AddWithValue("type", type);
            command.Parameters.AddWithValue("flightHours", flightHours);
            command.ExecuteNonQuery();
        }
    }

    public DataTable SelectAirplanes()
    {
        string query = "SELECT * FROM Airplane";
        using (OleDbCommand command = new OleDbCommand(query, connection))
        {
            using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}