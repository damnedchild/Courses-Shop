using System;
using System.Windows;
using System.Windows.Controls;
using Courses_Shop.Pages;
using System.Windows.Navigation;
using System.Data.SqlClient;
using System.Data;
using System.Linq;

namespace Courses_Shop
{
    public partial class MainWindow : Window
    {
        private string _currentUserFullName;
        private int _currentUserId;
        private int _currentUserRoleId;

        public MainWindow(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
            LoadUserData();
            CheckAdminAccess();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            if (this == Application.Current.MainWindow)
            {
                Application.Current.Shutdown();
            }
        }

        private void LoadUserData()
        {
            try
            {
                using (SqlDataReader reader = App.ExecuteQuery(
                    @"SELECT u.FirstName, u.LastName, u.RoleId, r.RoleName 
                      FROM Users u 
                      JOIN Roles r ON u.RoleId = r.RoleId 
                      WHERE u.UserId = @UserId",
                    new SqlParameter("@UserId", _currentUserId)))
                {
                    if (reader.Read())
                    {
                        _currentUserFullName = $"{reader["FirstName"]} {reader["LastName"]}";
                        _currentUserRoleId = (int)reader["RoleId"];
                        string roleName = reader["RoleName"].ToString();

                        UserWelcomeText.Text = $"Добро пожаловать, {_currentUserFullName} ({roleName})";
                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        App.LogoutUser(this);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных пользователя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                App.LogoutUser(this);
            }
        }

        private void CheckAdminAccess()
        {
            StaffBtn.Visibility = _currentUserRoleId == 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            App.LogoutUser(this);
        }

        private void CatalogBtn_Click(object sender, RoutedEventArgs e)
        {
            SwitchToPage(new CatalogPage());
        }

        private void ClientsBtn_Click(object sender, RoutedEventArgs e)
        {
            SwitchToPage(new ClientsPage());
        }

        private void StaffBtn_Click(object sender, RoutedEventArgs e)
        {
            SwitchToPage(new StaffPage());
        }

        private void SignUpBtn_Click(object sender, RoutedEventArgs e)
        {
            SwitchToPage(new SignUpPage());
        }

        private void AccountBtn_Click(object sender, RoutedEventArgs e)
        {
            SwitchToPage(new PersonalAccPage());
        }

        private void AboutBtn_Click(object sender, RoutedEventArgs e)
        {
            SwitchToPage(new AboutPage());
        }

        private void SwitchToPage(Page newPage)
        {
            var containerWindow = new Window
            {
                Title = Title,
                Width = Width,
                Height = Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Content = new Frame { Content = newPage }
            };
            containerWindow.Closed += (s, args) => Show();
            containerWindow.Show();
            Hide();
        }
    }
}