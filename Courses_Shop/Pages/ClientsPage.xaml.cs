using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Courses_Shop.Pages
{
    public partial class ClientsPage : Page
    {
        public ObservableCollection<Client> Clients { get; set; }

        public ClientsPage()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            Clients = new ObservableCollection<Client>();
            using (var reader = App.ExecuteQuery("SELECT ClientId, FirstName + ' ' + LastName, Email, Phone FROM Clients"))
            {
                while (reader.Read())
                {
                    Clients.Add(new Client
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        Phone = reader.GetString(3)
                    });
                }
            }
            ClientsDataGrid.ItemsSource = Clients;
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var newClient = new Client
            {
                FullName = "Новый клиент",
                Email = "new@example.com",
                Phone = "+7 (000) 000-0000"
            };

            App.ExecuteNonQuery(
                "INSERT INTO Clients (FirstName, LastName, Email, Phone) VALUES (@FirstName, @LastName, @Email, @Phone)",
                new SqlParameter("@FirstName", newClient.FullName.Split(' ')[0]),
                new SqlParameter("@LastName", newClient.FullName.Split(' ').Length > 1 ? newClient.FullName.Split(' ')[1] : ""),
                new SqlParameter("@Email", newClient.FullName),
                new SqlParameter("@Phone", newClient.Phone)
            );

            Clients.Add(newClient);
        }

        private void ExportData_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данные экспортированы", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is Window window && window.Owner is MainWindow mainWindow)
            {
                mainWindow.Show();
                window.Close();
            }
        }
    }

    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}