using System.Windows;
using SchoolManagementApp.ViewModel;

namespace SchoolManagementApp.View
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            this.DataContext = new LoginViewModel();
        }
    }
}