using System;
using System.Data.Linq.Mapping;
[Table(Name = "Student")]
public class Student
{
    [Column(IsPrimaryKey = true)]
    public int STUDENT_ID;
    [Column]
    public string SURNAME;
    [Column]
    public string NAME;
    [Column]
    public int STIPEND;
    [Column]
    public int KURS;
    [Column]
    public string CITY;
    [Column]
    public DateTime BIRTHDAY;
    [Column]
    public int UNIV_ID;
}