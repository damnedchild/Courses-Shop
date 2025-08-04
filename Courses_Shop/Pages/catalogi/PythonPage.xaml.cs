using System.Windows;
using System.Windows.Controls;

namespace Courses_Shop.Pages.catalogi
{
    public partial class PythonPage : Page
    {
        public PythonPage()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void EnrollButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вы успешно записаны на курс Python!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}