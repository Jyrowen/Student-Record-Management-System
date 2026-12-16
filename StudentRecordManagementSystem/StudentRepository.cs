using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class StudentRepository
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentRecordsDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;";

        public void TestConnection()
        {
            using var connection =
                new SqlConnection(connectionString);

            connection.Open();
        }

        public List<Student> GetAll()
        {
            var students = new List<Student>();

            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "SELECT StudentId, FullName, Course, YearLevel " +
                "FROM dbo.Students ORDER BY StudentId";

            using var command =
                new SqlCommand(sql, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetInt32(3)
                ));
            }

            return students;
        }

        public int Add(Student student)
        {
            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "INSERT INTO dbo.Students " +
                "(FullName, Course, YearLevel) " +
                "VALUES (@FullName, @Course, @YearLevel)";

            using var command =
                new SqlCommand(sql, connection);

            AddStudentParameters(command, student);

            connection.Open();
            return command.ExecuteNonQuery();
        }

        public int Update(Student student)
        {
            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "UPDATE dbo.Students SET " +
                "FullName = @FullName, " +
                "Course = @Course, " +
                "YearLevel = @YearLevel " +
                "WHERE StudentId = @StudentId";

            using var command =
                new SqlCommand(sql, connection);

            AddStudentParameters(command, student);

            command.Parameters.Add(
                "@StudentId", SqlDbType.Int
            ).Value = student.StudentId;

            connection.Open();
            return command.ExecuteNonQuery();
        }

        public int Delete(int studentId)
        {
            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "DELETE FROM dbo.Students " +
                "WHERE StudentId = @StudentId";

            using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@StudentId", SqlDbType.Int
            ).Value = studentId;

            connection.Open();
            return command.ExecuteNonQuery();
        }

        private static void AddStudentParameters(
            SqlCommand command, Student student)
        {
            command.Parameters.Add(
                "@FullName", SqlDbType.NVarChar, 100
            ).Value = student.FullName;

            command.Parameters.Add(
                "@Course", SqlDbType.NVarChar, 20
            ).Value = student.Course;

            command.Parameters.Add(
                "@YearLevel", SqlDbType.Int
            ).Value = student.YearLevel;
        }
    }
}