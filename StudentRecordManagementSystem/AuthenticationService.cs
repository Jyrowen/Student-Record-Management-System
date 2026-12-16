using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public static class AuthenticationService
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentRecordsDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;";

        private const int Iterations = 600_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        private static byte[] HashPassword(
            string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);
        }

        public static bool HasUsers()
        {
            using var connection =
                new SqlConnection(ConnectionString);

            const string sql =
                "SELECT COUNT(*) FROM dbo.Users";

            using var command =
                new SqlCommand(sql, connection);

            connection.Open();

            return Convert.ToInt32(
                command.ExecuteScalar()) > 0;
        }

        public static bool CreateInitialUser(
            string username, string password)
        {
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(username)
                || username.Length > 50)
            {
                throw new ArgumentException(
                    "Enter a valid username.");
            }

            if (string.IsNullOrWhiteSpace(password)
                || password.Length < 8)
            {
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");
            }

            byte[] salt =
                RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash =
                HashPassword(password, salt);

            using var connection =
                new SqlConnection(ConnectionString);

            connection.Open();

            using var transaction =
                connection.BeginTransaction(
                    IsolationLevel.Serializable);

            const string sql = """
                INSERT INTO dbo.Users
                    (Username, Salt, Hash)
                SELECT @Username, @Salt, @Hash
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Users WITH (UPDLOCK, HOLDLOCK)
                );
                """;

            using var command =
                new SqlCommand(
                    sql, connection, transaction);

            command.Parameters.Add(
                "@Username",
                SqlDbType.NVarChar, 50).Value = username;

            command.Parameters.Add(
                "@Salt",
                SqlDbType.VarBinary, SaltSize).Value = salt;

            command.Parameters.Add(
                "@Hash",
                SqlDbType.VarBinary, HashSize).Value = hash;

            int affected = command.ExecuteNonQuery();

            transaction.Commit();

            return affected == 1;
        }

        public static bool ValidateLogin(
            string username, string password)
        {
            username = username.Trim();

            if (username.Length == 0
                || username.Length > 50
                || string.IsNullOrEmpty(password))
            {
                return false;
            }

            using var connection =
                new SqlConnection(ConnectionString);

            const string sql = """
                SELECT Salt, Hash
                FROM dbo.Users
                WHERE Username = @Username;
                """;

            using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@Username",
                SqlDbType.NVarChar, 50).Value = username;

            connection.Open();

            using var reader =
                command.ExecuteReader();

            bool found = reader.Read();

            byte[] salt = found
                ? (byte[])reader["Salt"]
                : RandomNumberGenerator.GetBytes(SaltSize);

            byte[] storedHash = found
                ? (byte[])reader["Hash"]
                : new byte[HashSize];

            byte[] enteredHash =
                HashPassword(password, salt);

            bool matches =
                CryptographicOperations.FixedTimeEquals(
                    enteredHash, storedHash);

            return found && matches;
        }
    }
}
