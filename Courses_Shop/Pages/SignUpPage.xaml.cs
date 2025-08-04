using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using Courses_Shop.Models;

namespace Courses_Shop.Pages
{
    public partial class SignUpPage : Page
    {
        private List<Course> courses;

        public SignUpPage()
        {
            InitializeComponent();
            LoadCourses();
        }

        private void LoadCourses()
        {
            courses = new List<Course>();
            using (var reader = App.ExecuteQuery(
                "SELECT CourseId, CourseName, Description, Price, MonthlyPrice, DurationMonths " +
                "FROM Courses WHERE IsActive = 1"))
            {
                while (reader.Read())
                {
                    var course = new Course
                    {
                        CourseId = reader.GetInt32(0),
                        CourseName = reader.GetString(1),
                        Description = reader.GetString(2),
                        Price = reader.GetDecimal(3),
                        DurationMonths = reader.GetInt32(5)
                    };
                    if (!reader.IsDBNull(4))
                        course.MonthlyPrice = reader.GetDecimal(4);
                    courses.Add(course);
                }
            }
        }

        private void EnrollButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LastNameBox.Text) || string.IsNullOrEmpty(FirstNameBox.Text) || string.IsNullOrEmpty(SearchCourseBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля (помечены *)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ищем курс по названию
            Course selectedCourse = null;
            foreach (var course in courses)
            {
                if (course.CourseName.Equals(SearchCourseBox.Text, StringComparison.OrdinalIgnoreCase))
                {
                    selectedCourse = course;
                    break;
                }
            }

            if (selectedCourse == null)
            {
                MessageBox.Show("Курс не найден! Введите точное название курса (например, C#, Python, Web).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Добавляем клиента
                App.ExecuteNonQuery(
                    "INSERT INTO Clients (FirstName, LastName, MiddleName, Email, Phone) " +
                    "VALUES (@FirstName, @LastName, @MiddleName, @Email, @Phone)",
                    new SqlParameter("@FirstName", FirstNameBox.Text),
                    new SqlParameter("@LastName", LastNameBox.Text),
                    new SqlParameter("@MiddleName", MiddleNameBox.Text ?? (object)DBNull.Value),
                    new SqlParameter("@Email", string.Format("{0}.{1}@example.com", FirstNameBox.Text.ToLower(), LastNameBox.Text.ToLower())),
                    new SqlParameter("@Phone", "+7 (000) 000-0000")
                );

                // Получаем ID нового клиента
                int clientId;
                using (var reader = App.ExecuteQuery("SELECT MAX(ClientId) FROM Clients"))
                {
                    if (!reader.Read())
                        throw new Exception("Не удалось получить ID клиента");
                    clientId = reader.GetInt32(0);
                }

                // Записываем на курс
                App.ExecuteNonQuery(
                    "INSERT INTO Enrollments (ClientId, CourseId, PaymentType) VALUES (@ClientId, @CourseId, @PaymentType)",
                    new SqlParameter("@ClientId", clientId),
                    new SqlParameter("@CourseId", selectedCourse.CourseId),
                    new SqlParameter("@PaymentType", "Full")
                );

                MessageBox.Show($"Вы успешно записаны на курс {selectedCourse.CourseName}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                BackButton_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка записи: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                // Если навигация назад невозможна, открываем главное окно
                var mainWindow = new MainWindow(App.CurrentUserId);
                mainWindow.Show();

                // Закрываем текущее окно, если это возможно
                var window = Window.GetWindow(this);
                if (window != null)
                {
                    window.Close();
                }
            }
        }
    }
}