using System;
using System.Data.SqlClient;
using System.Windows;

namespace Courses_Shop
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                App.ExecuteNonQuery(
                    "INSERT INTO Users (Username, Password, FirstName, LastName, Email, RoleId) " +
                    "VALUES (@Username, @Password, @FirstName, @LastName, @Email, 3)",
                    new SqlParameter("@Username", EmailTextBox.Text),
                    new SqlParameter("@Password", PasswordBox.Password),
                    new SqlParameter("@FirstName", FirstNameTextBox.Text),
                    new SqlParameter("@LastName", LastNameTextBox.Text),
                    new SqlParameter("@Email", EmailTextBox.Text)
                );

                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Вместо SwitchWindow используем новую логику
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            // Вместо SwitchWindow используем новую логику
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}