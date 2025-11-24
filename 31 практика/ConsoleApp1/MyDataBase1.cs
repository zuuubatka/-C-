using System;
using System.Data;
using System.Data.SqlClient;

public class MyDataBase1
{
    private string connectionString;
    private SqlConnection connection;

    public MyDataBase1()
    {
        connectionString = "Server=DESKTOP-JMIMQ44;Database=Airplane;Integrated Security=True;";
        connection = new SqlConnection(connectionString);
        OpenConnection(); 
    }

    public void OpenConnection()
    {
        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
        }
    }

    public void CloseConnection()
    {
        if (connection.State != ConnectionState.Closed)
        {
            connection.Close();
        }
    }

    public void InsertAirplane(int serialNumber, string model, int year, string type, int flightHours)
    {
        string query = $"INSERT INTO Air (SerialNumber, Model, Year, Type, FlightHours) VALUES (@serialNumber, @model, @year, @type, @flightHours)";
        using (var command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@serialNumber", serialNumber);
            command.Parameters.AddWithValue("@model", model);
            command.Parameters.AddWithValue("@year", year);
            command.Parameters.AddWithValue("@type", type);
            command.Parameters.AddWithValue("@flightHours", flightHours);
            command.ExecuteNonQuery();
        }
    }

    public DataTable SelectAirplanes()
    {
        DataTable dataTable = new DataTable();
        string query = "SELECT * FROM Air";
        using (var command = new SqlCommand(query, connection))
        {
            using (var adapter = new SqlDataAdapter(command))
            {
                adapter.Fill(dataTable);
            }
        }
        return dataTable;
    }

    public void Disconnect()
    {
        CloseConnection();
    }
}