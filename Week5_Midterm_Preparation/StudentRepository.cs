using Microsoft.Data.SqlClient;
using System.Data;

namespace Week4_StudentRecords;

public sealed class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Student> GetAll()
    {
        var students = new List<Student>();
        const string sql = """
            SELECT StudentId, FullName, Course, YearLevel
            FROM dbo.Students
            ORDER BY StudentId;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            students.Add(new Student
            {
                StudentId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Course = reader.GetString(2),
                YearLevel = reader.GetInt32(3)
            });
        }
        return students;
    }

    public int Add(Student student)
    {
        const string sql = """
            INSERT INTO dbo.Students (FullName, Course, YearLevel)
            VALUES (@FullName, @Course, @YearLevel);
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        AddStudentParameters(command, student);
        connection.Open();
        return command.ExecuteNonQuery();
    }

    public int Update(Student student)
    {
        const string sql = """
            UPDATE dbo.Students
            SET FullName = @FullName,
                Course = @Course,
                YearLevel = @YearLevel
            WHERE StudentId = @StudentId;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        AddStudentParameters(command, student);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = student.StudentId;
        connection.Open();
        return command.ExecuteNonQuery();
    }

    public int Delete(int studentId)
    {
        const string sql = "DELETE FROM dbo.Students WHERE StudentId = @StudentId;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
        connection.Open();
        return command.ExecuteNonQuery();
    }

    private static void AddStudentParameters(SqlCommand command, Student student)
    {
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
        command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
        command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;
    }
}
