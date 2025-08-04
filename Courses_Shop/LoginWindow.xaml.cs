using System;
using System.Data.SqlClient;
using System.Windows;

namespace Courses_Shop
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTextBox.Text) || string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var reader = App.ExecuteQuery(
                    "SELECT UserId, Username FROM Users WHERE Username = @Username AND Password = @Password",
                    new SqlParameter("@Username", LoginTextBox.Text.Trim()),
                    new SqlParameter("@Password", PasswordBox.Password.Trim())))
                {
                    if (reader.Read())
                    {
                        App.CurrentUserId = reader.GetInt32(0);
                        App.CurrentUserName = reader.GetString(1);
                        App.CurrentUserRole = "User";

                        App.NavigateToMainWindow(App.CurrentUserId);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterHyperlink_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }
    }
}