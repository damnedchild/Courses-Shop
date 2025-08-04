using System.Windows;
using System.Windows.Controls;

namespace Courses_Shop.Pages
{
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
        }

        private void CSharpButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new catalogi.CsharpPage());
        }

        private void WebButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new catalogi.WebPage());
        }

        private void PythonButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new catalogi.PythonPage());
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