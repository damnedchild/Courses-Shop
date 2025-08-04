using System.Windows;
using System.Windows.Controls;

namespace Courses_Shop.Pages.catalogi
{
    public partial class CsharpPage : Page
    {
        public CsharpPage()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}