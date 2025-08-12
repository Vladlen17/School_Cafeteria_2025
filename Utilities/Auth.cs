using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace School.Cafeteria.Manager
{
    public static class Auth
    {
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["School.Cafeteria.Properties.Settings.School_cafeteriaConnectionString"].ConnectionString;

        // Аутентификация пользователя
        public static bool Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand("SELECT PasswordHash, Salt FROM Users WHERE Username = @Username", connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return false;

                        var storedHash = reader["PasswordHash"].ToString();
                        var salt = reader["Salt"].ToString();
                        return storedHash == HashPassword(password, salt);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Authentication failed", ex);
                return false;
            }
        }

        // Регистрация нового пользователя
        public static bool RegisterUser(string username, string password, string role = "User")
        {
            if (!IsPasswordValid(password))
                throw new ArgumentException("Password does not meet complexity requirements");

            if (UserExists(username))
                throw new ArgumentException("Username already exists");

            var salt = GenerateSalt();
            var passwordHash = HashPassword(password, salt);

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(
                    "INSERT INTO Users (Username, PasswordHash, Salt, Role) VALUES (@Username, @PasswordHash, @Salt, @Role)",
                    connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    command.Parameters.AddWithValue("@Salt", salt);
                    command.Parameters.AddWithValue("@Role", role);

                    connection.Open();
                    return command.ExecuteNonQuery() == 1;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("User registration failed", ex);
                return false;
            }
        }

        // Обновление пароля
        public static bool UpdatePassword(string username, string newPassword)
        {
            if (!IsPasswordValid(newPassword))
                throw new ArgumentException("New password does not meet complexity requirements");

            var salt = GenerateSalt();
            var newHash = HashPassword(newPassword, salt);

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(
                    "UPDATE Users SET PasswordHash = @PasswordHash, Salt = @Salt WHERE Username = @Username",
                    connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", newHash);
                    command.Parameters.AddWithValue("@Salt", salt);

                    connection.Open();
                    return command.ExecuteNonQuery() == 1;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Password update failed", ex);
                return false;
            }
        }

        // Получение роли пользователя
        public static string GetUserRole(string username)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand("SELECT Role FROM Users WHERE Username = @Username", connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    connection.Open();

                    var result = command.ExecuteScalar();
                    return result?.ToString() ?? "Guest";
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Role retrieval failed", ex);
                return "Guest";
            }
        }

        #region Helper Methods

        private static string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                var combinedBytes = Encoding.UTF8.GetBytes(password + salt);
                var hashBytes = sha256.ComputeHash(combinedBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        private static string GenerateSalt()
        {
            var saltBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        private static bool UserExists(string username)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username", connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        private static bool IsPasswordValid(string password)
        {
            // Минимум 8 символов, минимум 1 цифра и 1 специальный символ
            var regex = new Regex(@"^(?=.*[0-9])(?=.*[!@#$%^&*])[a-zA-Z0-9!@#$%^&*]{8,}$");
            return regex.IsMatch(password);
        }

        #endregion
    }

    
    public static class Logger
    {
        public static void LogError(string message, Exception ex)
        {
            
            File.AppendAllText("logs.txt", $"{DateTime.Now}: {message} - {ex}\n");
        }
    }
}