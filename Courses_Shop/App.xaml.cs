using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace Courses_Shop
{
    public partial class App : Application
    {
        private static readonly string ConnectionString = "Server=.;Database=CoursesShopDB;Trusted_Connection=True;";

        public static string CurrentUserName { get; set; }
        public static string CurrentUserRole { get; set; }
        public static int CurrentUserId { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось подключиться к базе данных.\nОшибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        public static void NavigateToMainWindow(int userId)
        {
            var existingWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

            if (existingWindow != null)
            {
                existingWindow.Show();
                existingWindow.Activate();
            }
            else
            {
                var mainWindow = new MainWindow(userId);
                mainWindow.Show();
            }
        }

        public static void LogoutUser(Window currentWindow)
        {
            CurrentUserName = null;
            CurrentUserRole = null;
            CurrentUserId = 0;

            var loginWindow = new LoginWindow();
            loginWindow.Show();

            currentWindow?.Close();
        }

        public static bool IsAdmin()
        {
            return CurrentUserRole == "Admin";
        }

        public static SqlDataReader ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            try
            {
                var connection = new SqlConnection(ConnectionString);
                connection.Open();
                var command = new SqlCommand(query, connection);
                command.Parameters.AddRange(parameters);
                return command.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка выполнения запроса: {ex.Message}", ex);
            }
        }

        public static void ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parameters);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка выполнения команды: {ex.Message}", ex);
            }
        }
    }
}