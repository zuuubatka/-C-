using System.Data.Linq;

public class StudentsContext : DataContext
{
    public Table<Student> Students;
    public StudentsContext(string connectionString) : base(connectionString) { }
}