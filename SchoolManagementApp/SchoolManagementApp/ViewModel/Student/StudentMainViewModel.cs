using SchoolManagementApp.Model;
using SchoolManagementApp.View;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel.Student
{
    public class StudentMainViewModel : BaseViewModel
    {
        private User _currentUser;
        public User CurrentUser { get => _currentUser; set { _currentUser = value; OnPropertyChanged(); } }

        private object _currentView;
        public object CurrentView { get => _currentView; set { _currentView = value; OnPropertyChanged(); } }

        public string Title { get; set; } = "Cổng thông tin Sinh viên";

        // Commands
        public ICommand LogoutCommand { get; set; }
        public ICommand OpenEditProfileCommand { get; set; }
        public ICommand ShowHomeCommand { get; set; }

        public StudentMainViewModel()
        {
            ShowHomeCommand = new RelayCommand<object>((p) => CurrentView = new StudentHomeViewModel());

            LogoutCommand = new RelayCommand<Window>((p) =>
            {
                new LoginWindow().Show();
                p?.Close();
            });

            OpenEditProfileCommand = new RelayCommand<object>((p) =>
            {
                if (CurrentUser == null) return;
                var vm = new EditProfileViewModel(CurrentUser.Id);
                var win = new EditProfileWindow(); win.DataContext = vm; win.ShowDialog();
            });

            // Mặc định hiện trang chủ
            CurrentView = new StudentHomeViewModel();
        }

        public void SetCurrentUser(User user)
        {
            CurrentUser = user;
            Title = $"Sinh viên: {user.DisplayName}";
            OnPropertyChanged(nameof(Title));
        }
    }
}