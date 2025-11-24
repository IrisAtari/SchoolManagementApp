using SchoolManagementApp.Model;
using SchoolManagementApp.View;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel.Teacher
{
    public class TeacherMainViewModel : BaseViewModel
    {
        // User đang đăng nhập
        private User _currentUser;
        public User CurrentUser { get => _currentUser; set { _currentUser = value; OnPropertyChanged(); } }

        // 🔥 BIẾN QUAN TRỌNG: MÀN HÌNH ĐANG HIỂN THỊ 🔥
        private object _currentView;
        public object CurrentView { get => _currentView; set { _currentView = value; OnPropertyChanged(); } }

        private string _title = "Cổng thông tin Giảng viên";
        public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }

        // Commands chuyển trang
        public ICommand ShowHomeCommand { get; set; }
        public ICommand ShowBookingCommand { get; set; }
        public ICommand ShowReportCommand { get; set; }
        public ICommand ShowHistoryCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand OpenEditProfileCommand { get; set; }

        public TeacherMainViewModel()
        {
            // Command chuyển trang
            ShowHomeCommand = new RelayCommand<object>((p) => CurrentView = new TeacherHomeViewModel(CurrentUser));

            // (Tạm thời chưa có Booking/Report ViewModel thì để trống hoặc hiện thông báo)
            ShowBookingCommand = new RelayCommand<object>((p) =>
            {
                if (CurrentUser != null)
                    CurrentView = new TeacherBookingViewModel(CurrentUser);
            });
            ShowReportCommand = new RelayCommand<object>((p) =>
            {
                if (CurrentUser != null)
                    CurrentView = new TeacherReportViewModel(CurrentUser);
            });
            ShowHistoryCommand = new RelayCommand<object>((p) =>
            {
                if (CurrentUser != null)
                    CurrentView = new TeacherRequestsViewModel(CurrentUser);
            });
            // Command hệ thống
            LogoutCommand = new RelayCommand<Window>((p) => { new LoginWindow().Show(); p?.Close(); });

            OpenEditProfileCommand = new RelayCommand<object>((p) =>
            {
                if (CurrentUser == null) return;
                var vm = new EditProfileViewModel(CurrentUser.Id);
                var win = new EditProfileWindow(); win.DataContext = vm; win.ShowDialog();
            });
        }

        // Hàm nhận User từ Login
        public void SetCurrentUser(User user)
        {
            CurrentUser = user;
            Title = $"Giảng viên: {user.DisplayName}";

            // Mặc định vào là mở màn hình Trang chủ (Lịch) ngay
            CurrentView = new TeacherHomeViewModel(CurrentUser);
        }
    }
}