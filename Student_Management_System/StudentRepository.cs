
using Microsoft.Data.Sqlite;

namespace StudentManagementSystem;

public class StudentRepository
{
    private readonly string connectionString =
        "Data Source=students.db";

    public StudentRepository()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Students (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                StudentNumber TEXT NOT NULL UNIQUE,
                FirstName TEXT NOT NULL,
                LastName TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE,
                Course TEXT NOT NULL,
                YearOfStudy INTEGER NOT NULL
            );";

        command.ExecuteNonQuery();
    }

    // ADD STUDENT
    public void AddStudent(Student student)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Students
            (StudentNumber, FirstName, LastName, Email, Course, YearOfStudy)
            VALUES
            ($number, $first, $last, $email, $course, $year);";

        command.Parameters.AddWithValue("$number", student.StudentNumber);
        command.Parameters.AddWithValue("$first", student.FirstName);
        command.Parameters.AddWithValue("$last", student.LastName);
        command.Parameters.AddWithValue("$email", student.Email);
        command.Parameters.AddWithValue("$course", student.Course);
        command.Parameters.AddWithValue("$year", student.YearOfStudy);

        command.ExecuteNonQuery();
    }

    // VIEW ALL STUDENTS
    public List<Student> GetStudents()
    {
        List<Student> students = new();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Students";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            students.Add(new Student
            {
                Id = reader.GetInt32(0),
                StudentNumber = reader.GetString(1),
                FirstName = reader.GetString(2),
                LastName = reader.GetString(3),
                Email = reader.GetString(4),
                Course = reader.GetString(5),
                YearOfStudy = reader.GetInt32(6)
            });
        }

        return students;
    }

    // SEARCH STUDENT
    public Student? SearchStudent(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText =
            "SELECT * FROM Students WHERE Id = $id";

        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Student
            {
                Id = reader.GetInt32(0),
                StudentNumber = reader.GetString(1),
                FirstName = reader.GetString(2),
                LastName = reader.GetString(3),
                Email = reader.GetString(4),
                Course = reader.GetString(5),
                YearOfStudy = reader.GetInt32(6)
            };
        }

        return null;
    }

    // UPDATE STUDENT
    public void UpdateStudent(Student student)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Students SET
            StudentNumber = $number,
            FirstName = $first,
            LastName = $last,
            Email = $email,
            Course = $course,
            YearOfStudy = $year
            WHERE Id = $id;";

        command.Parameters.AddWithValue("$id", student.Id);
        command.Parameters.AddWithValue("$number", student.StudentNumber);
        command.Parameters.AddWithValue("$first", student.FirstName);
        command.Parameters.AddWithValue("$last", student.LastName);
        command.Parameters.AddWithValue("$email", student.Email);
        command.Parameters.AddWithValue("$course", student.Course);
        command.Parameters.AddWithValue("$year", student.YearOfStudy);

        command.ExecuteNonQuery();
    }

    // DELETE STUDENT
    public void DeleteStudent(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Students WHERE Id = $id";

        command.Parameters.AddWithValue("$id", id);

        command.ExecuteNonQuery();
    }
}