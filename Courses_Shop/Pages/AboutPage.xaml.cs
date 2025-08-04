using System.Windows;
using System.Windows.Controls;

namespace Courses_Shop.Pages
{
    public partial class AboutPage : Page
    {
        public AboutPage()
        {
            InitializeComponent();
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
}