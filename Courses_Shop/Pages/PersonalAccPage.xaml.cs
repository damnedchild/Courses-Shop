using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Courses_Shop.Pages
{
    public partial class PersonalAccPage : Page
    {
        public PersonalAccPage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            if (App.CurrentUserId <= 0) return;

            try
            {
                using (var reader = App.ExecuteQuery(
                    "SELECT FirstName, LastName, MiddleName FROM Users WHERE UserId = @UserId",
                    new SqlParameter("@UserId", App.CurrentUserId)))
                {
                    if (reader.Read())
                    {
                        FirstNameBox.Text = reader.GetString(0);
                        LastNameBox.Text = reader.GetString(1);
                        MiddleNameBox.Text = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.ExecuteNonQuery(
                    "UPDATE Users SET FirstName = @FirstName, LastName = @LastName, MiddleName = @MiddleName WHERE UserId = @UserId",
                    new SqlParameter("@FirstName", FirstNameBox.Text),
                    new SqlParameter("@LastName", LastNameBox.Text),
                    new SqlParameter("@MiddleName", string.IsNullOrEmpty(MiddleNameBox.Text) ? DBNull.Value : (object)MiddleNameBox.Text),
                    new SqlParameter("@UserId", App.CurrentUserId)
                );
                MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window != null)
            {
                // Сбрасываем данные пользователя
                App.CurrentUserName = null;
                App.CurrentUserRole = null;
                App.CurrentUserId = 0;

                // Открываем окно входа
                var loginWindow = new LoginWindow();
                loginWindow.Show();

                // Закрываем текущее окно
                window.Close();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Создаем новую страницу каталога
            CatalogPage catalogPage = new CatalogPage();

            // Переходим на новую страницу
            this.NavigationService.Navigate(catalogPage);

            Window.GetWindow(this)?.Close();
        }

        private void B_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }
    }
}