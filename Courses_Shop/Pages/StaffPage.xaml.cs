using System;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Courses_Shop.Pages
{
    public partial class StaffPage : Page
    {
        public ObservableCollection<Teacher> Teachers { get; set; }
        private int _currentTeacherId = -1;
        private bool _isEditMode = false;

        public StaffPage()
        {
            InitializeComponent();
            LoadTeachers();
            TeachersDataGrid.ItemsSource = Teachers;
            SetEditMode(false);
        }

        private void LoadTeachers()
        {
            Teachers = new ObservableCollection<Teacher>();
            try
            {
                using (var reader = App.ExecuteQuery(
                    "SELECT TeacherId, LastName, FirstName, MiddleName, Specialization, " +
                    "ExperienceYears, Email, Phone, Bio FROM Teachers"))
                {
                    while (reader.Read())
                    {
                        Teachers.Add(new Teacher
                        {
                            TeacherId = reader.GetInt32(0),
                            LastName = reader.GetString(1),
                            FirstName = reader.GetString(2),
                            MiddleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            Specialization = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            ExperienceYears = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                            Email = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                            Phone = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                            Bio = reader.IsDBNull(8) ? string.Empty : reader.GetString(8),
                            FullName = $"{reader.GetString(1)} {reader.GetString(2)}"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки преподавателей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            App.NavigateToMainWindow(App.CurrentUserId);

            var currentWindow = Window.GetWindow(this);
            if (currentWindow != null && currentWindow != Application.Current.MainWindow)
            {
                currentWindow.Close();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchBox.Text.ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                TeachersDataGrid.ItemsSource = Teachers;
            }
            else
            {
                TeachersDataGrid.ItemsSource = Teachers.Where(t =>
                    t.FullName.ToLower().Contains(searchText) ||
                    (t.Specialization != null && t.Specialization.ToLower().Contains(searchText)) ||
                    (t.Email != null && t.Email.ToLower().Contains(searchText)));
            }
        }

        private void TeachersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TeachersDataGrid.SelectedItem is Teacher selectedTeacher)
            {
                _currentTeacherId = selectedTeacher.TeacherId;
                LastNameBox.Text = selectedTeacher.LastName;
                FirstNameBox.Text = selectedTeacher.FirstName;
                MiddleNameBox.Text = selectedTeacher.MiddleName;
                SpecializationBox.Text = selectedTeacher.Specialization;
                ExperienceBox.Text = selectedTeacher.ExperienceYears.ToString();
                EmailBox.Text = selectedTeacher.Email;
                PhoneBox.Text = selectedTeacher.Phone;
                BioBox.Text = selectedTeacher.Bio;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _isEditMode = false;
            _currentTeacherId = -1;
            ClearForm();
            SetEditMode(true);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (TeachersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите преподавателя для редактирования", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _isEditMode = true;
            SetEditMode(true);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TeachersDataGrid.SelectedItem is Teacher selectedTeacher)
            {
                var result = MessageBox.Show($"Удалить преподавателя {selectedTeacher.FullName}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var reader = App.ExecuteQuery(
                            "SELECT COUNT(*) FROM CourseTeachers WHERE TeacherId = @TeacherId",
                            new SqlParameter("@TeacherId", selectedTeacher.TeacherId)))
                        {
                            if (reader.Read() && reader.GetInt32(0) > 0)
                            {
                                MessageBox.Show("Нельзя удалить преподавателя, так как он ведет курсы",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }
                        }

                        App.ExecuteNonQuery("DELETE FROM Teachers WHERE TeacherId = @TeacherId",
                            new SqlParameter("@TeacherId", selectedTeacher.TeacherId));

                        Teachers.Remove(selectedTeacher);
                        ClearForm();
                        MessageBox.Show("Преподаватель удален", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите преподавателя для удаления", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(SpecializationBox.Text) ||
                !int.TryParse(ExperienceBox.Text, out int experience))
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя, Специализация, Опыт)",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_isEditMode)
                {
                    App.ExecuteNonQuery(
                        "UPDATE Teachers SET LastName = @LastName, FirstName = @FirstName, " +
                        "MiddleName = @MiddleName, Specialization = @Specialization, " +
                        "ExperienceYears = @ExperienceYears, Email = @Email, Phone = @Phone, " +
                        "Bio = @Bio WHERE TeacherId = @TeacherId",
                        new SqlParameter("@TeacherId", _currentTeacherId),
                        new SqlParameter("@LastName", LastNameBox.Text.Trim()),
                        new SqlParameter("@FirstName", FirstNameBox.Text.Trim()),
                        new SqlParameter("@MiddleName", string.IsNullOrWhiteSpace(MiddleNameBox.Text) ?
                            DBNull.Value : (object)MiddleNameBox.Text.Trim()),
                        new SqlParameter("@Specialization", SpecializationBox.Text.Trim()),
                        new SqlParameter("@ExperienceYears", experience),
                        new SqlParameter("@Email", string.IsNullOrWhiteSpace(EmailBox.Text) ?
                            DBNull.Value : (object)EmailBox.Text.Trim()),
                        new SqlParameter("@Phone", string.IsNullOrWhiteSpace(PhoneBox.Text) ?
                            DBNull.Value : (object)PhoneBox.Text.Trim()),
                        new SqlParameter("@Bio", string.IsNullOrWhiteSpace(BioBox.Text) ?
                            DBNull.Value : (object)BioBox.Text.Trim())
                    );

                    var teacher = Teachers.FirstOrDefault(t => t.TeacherId == _currentTeacherId);
                    if (teacher != null)
                    {
                        teacher.LastName = LastNameBox.Text.Trim();
                        teacher.FirstName = FirstNameBox.Text.Trim();
                        teacher.MiddleName = MiddleNameBox.Text.Trim();
                        teacher.Specialization = SpecializationBox.Text.Trim();
                        teacher.ExperienceYears = experience;
                        teacher.Email = EmailBox.Text.Trim();
                        teacher.Phone = PhoneBox.Text.Trim();
                        teacher.Bio = BioBox.Text.Trim();
                        teacher.FullName = $"{LastNameBox.Text.Trim()} {FirstNameBox.Text.Trim()}";
                    }

                    MessageBox.Show("Данные преподавателя обновлены", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    App.ExecuteNonQuery(
                        "INSERT INTO Teachers (LastName, FirstName, MiddleName, Specialization, " +
                        "ExperienceYears, Email, Phone, Bio) VALUES (@LastName, @FirstName, " +
                        "@MiddleName, @Specialization, @ExperienceYears, @Email, @Phone, @Bio)",
                        new SqlParameter("@LastName", LastNameBox.Text.Trim()),
                        new SqlParameter("@FirstName", FirstNameBox.Text.Trim()),
                        new SqlParameter("@MiddleName", string.IsNullOrWhiteSpace(MiddleNameBox.Text) ?
                            DBNull.Value : (object)MiddleNameBox.Text.Trim()),
                        new SqlParameter("@Specialization", SpecializationBox.Text.Trim()),
                        new SqlParameter("@ExperienceYears", experience),
                        new SqlParameter("@Email", string.IsNullOrWhiteSpace(EmailBox.Text) ?
                            DBNull.Value : (object)EmailBox.Text.Trim()),
                        new SqlParameter("@Phone", string.IsNullOrWhiteSpace(PhoneBox.Text) ?
                            DBNull.Value : (object)PhoneBox.Text.Trim()),
                        new SqlParameter("@Bio", string.IsNullOrWhiteSpace(BioBox.Text) ?
                            DBNull.Value : (object)BioBox.Text.Trim())
                    );

                    LoadTeachers();
                    TeachersDataGrid.ItemsSource = Teachers;
                    MessageBox.Show("Преподаватель добавлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                SetEditMode(false);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            SetEditMode(false);
            ClearForm();
        }

        private void SetEditMode(bool editMode)
        {
            LastNameBox.IsEnabled = editMode;
            FirstNameBox.IsEnabled = editMode;
            MiddleNameBox.IsEnabled = editMode;
            SpecializationBox.IsEnabled = editMode;
            ExperienceBox.IsEnabled = editMode;
            EmailBox.IsEnabled = editMode;
            PhoneBox.IsEnabled = editMode;
            BioBox.IsEnabled = editMode;
            SaveButton.IsEnabled = editMode;
            CancelButton.IsEnabled = editMode;

            AddButton.IsEnabled = !editMode;
            EditButton.IsEnabled = !editMode && TeachersDataGrid.SelectedItem != null;
            DeleteButton.IsEnabled = !editMode && TeachersDataGrid.SelectedItem != null;
        }

        private void ClearForm()
        {
            LastNameBox.Text = string.Empty;
            FirstNameBox.Text = string.Empty;
            MiddleNameBox.Text = string.Empty;
            SpecializationBox.Text = string.Empty;
            ExperienceBox.Text = string.Empty;
            EmailBox.Text = string.Empty;
            PhoneBox.Text = string.Empty;
            BioBox.Text = string.Empty;
            _currentTeacherId = -1;
        }
    }

    public class Teacher
    {
        public int TeacherId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Specialization { get; set; }
        public int ExperienceYears { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Bio { get; set; }
        public string FullName { get; set; }
    }
}