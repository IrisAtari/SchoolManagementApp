using LiveCharts;
using LiveCharts.Wpf;
using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using SchoolManagementApp.View; // Chứa LoginWindow, EditProfileWindow
using SchoolManagementApp.View.Admin; // Chứa các UserControl Admin
using SchoolManagementApp.View.Schedule;
using SchoolManagementApp.View.Admin.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        // --- 1. THÔNG TIN CHUNG ---
        private User _currentUser;
        public User CurrentUser { get => _currentUser; set { _currentUser = value; OnPropertyChanged(); } }

        // Biến lưu View hiện tại (để hiển thị bên phải MainWindow)
        private object _currentView;
        public object CurrentView { get => _currentView; set { _currentView = value; OnPropertyChanged(); } }

        // Tiêu đề trang hiện tại
        private string _currentPageTitle = "TỔNG QUAN HỆ THỐNG";
        public string CurrentPageTitle { get => _currentPageTitle; set => SetProperty(ref _currentPageTitle, value); }
     

            // 1. KHAI BÁO CÁC BIẾN ẨN/HIỆN MENU
            private Visibility _isAccountVisible = Visibility.Collapsed;
            public Visibility IsAccountVisible { get => _isAccountVisible; set => SetProperty(ref _isAccountVisible, value); }

            private Visibility _isLectureHallVisible = Visibility.Collapsed;
            public Visibility IsLectureHallVisible { get => _isLectureHallVisible; set => SetProperty(ref _isLectureHallVisible, value); }

            private Visibility _isRequestVisible = Visibility.Collapsed;
            public Visibility IsRequestVisible { get => _isRequestVisible; set => SetProperty(ref _isRequestVisible, value); }

            private Visibility _isSystemVisible = Visibility.Collapsed;
            public Visibility IsSystemVisible { get => _isSystemVisible; set => SetProperty(ref _isSystemVisible, value); }


            // 2. CẬP NHẬT HÀM SetCurrentUser (Để kích hoạt kiểm tra quyền khi đăng nhập)
            public void SetCurrentUser(User user)
            {
                CurrentUser = user;

                // 🔥 GỌI HÀM PHÂN QUYỀN TẠI ĐÂY 🔥
                ApplyPermissions();
            }

            // 3. HÀM KIỂM TRA QUYỀN (Lấy từ DB lên để quyết định Ẩn/Hiện)
            private void ApplyPermissions()
            {
                if (CurrentUser == null) return;

                try
                {
                    using (var context = new SchoolDbContext())
                    {
                        var role = context.Roles.FirstOrDefault(r => r.Id == CurrentUser.RoleId);
                        if (role != null)
                        {
                            // Kiểm tra từng quyền trong Database
                            // Nếu True -> Visible (Hiện), Nếu False/Null -> Collapsed (Ẩn)

                            IsAccountVisible = (role.CanManageAccounts == true) ? Visibility.Visible : Visibility.Collapsed;

                            // Gom nhóm Giảng đường & Thiết bị vào chung 1 quyền
                            IsLectureHallVisible = (role.CanManageLectureHalls == true) ? Visibility.Visible : Visibility.Collapsed;

                            IsRequestVisible = (role.CanApproveRequests == true) ? Visibility.Visible : Visibility.Collapsed;

                            IsSystemVisible = (role.CanConfigSystem == true) ? Visibility.Visible : Visibility.Collapsed;
                        }
                    }
                }
                catch { }
            }
        

        // --- 2. DỮ LIỆU DASHBOARD (THỐNG KÊ & BIỂU ĐỒ) ---
        private int _dashboardTotalRooms; public int DashboardTotalRooms { get => _dashboardTotalRooms; set => SetProperty(ref _dashboardTotalRooms, value); }
        private int _dashboardBookingsToday; public int DashboardBookingsToday { get => _dashboardBookingsToday; set => SetProperty(ref _dashboardBookingsToday, value); }
        private int _dashboardDevicesBroken; public int DashboardDevicesBroken { get => _dashboardDevicesBroken; set => SetProperty(ref _dashboardDevicesBroken, value); }
        private int _dashboardUpcomingEvents; public int DashboardUpcomingEvents { get => _dashboardUpcomingEvents; set => SetProperty(ref _dashboardUpcomingEvents, value); }
        private string _dashboardBookingsPendingText; public string DashboardBookingsPendingText { get => _dashboardBookingsPendingText; set => SetProperty(ref _dashboardBookingsPendingText, value); }

        private SeriesCollection _devicePieSeries;
        public SeriesCollection DevicePieSeries { get => _devicePieSeries; set => SetProperty(ref _devicePieSeries, value); }

        private SeriesCollection _requestColumnSeries;
        public SeriesCollection RequestColumnSeries { get => _requestColumnSeries; set => SetProperty(ref _requestColumnSeries, value); }

        private string[] _requestLabels;
        public string[] RequestLabels { get => _requestLabels; set => SetProperty(ref _requestLabels, value); }

        public Func<double, string> YFormatter { get; set; }
        // Biểu đồ
        

        // --- 3. COMMANDS ---
        public ICommand LoadedWindowCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand OpenEditProfileCommand { get; set; }

        // Navigation Commands
        public ICommand ShowHomeCommand { get; set; }
        public ICommand ShowAccountCommand { get; set; }
        public ICommand LectureHallCommand { get; set; }
        public ICommand DeviceManagementCommand { get; set; }
        public ICommand OpenScheduleCommand { get; set; }
        public ICommand OpenExamScheduleCommand { get; set; }
        public ICommand ApproveRequestCommand { get; set; }
        public ICommand OpenRolesCommand { get; set; }
        public ICommand BackupCommand { get; set; }
        public ICommand ConfigureNotificationsCommand { get; set; }

        // ================= CONSTRUCTOR =================
        public MainViewModel()
        {
            // Mặc định vào là hiện Dashboard
            ShowHome();

            // --- KHỞI TẠO CÁC LỆNH CHUYỂN TRANG ---

            // 1. Trang chủ
            ShowHomeCommand = new RelayCommand<object>((p) => ShowHome());

            // 2. Quản lý Tài khoản
            ShowAccountCommand = new RelayCommand<object>((p) =>
            {
                var vm = new AccountManagementViewModel();
                CurrentView = new AccountManagementView { DataContext = vm };
                CurrentPageTitle = "QUẢN LÝ TÀI KHOẢN NGƯỜI DÙNG";
            });

            // 3. Quản lý Giảng đường
            LectureHallCommand = new RelayCommand<object>((p) =>
            {
                var vm = new LectureHallViewModel();
                CurrentView = new LectureHallView { DataContext = vm };
                CurrentPageTitle = "QUẢN LÝ GIẢNG ĐƯỜNG & PHÒNG HỌC";
            });

            // 4. Quản lý Thiết bị
            DeviceManagementCommand = new RelayCommand<object>((p) =>
            {
                var vm = new DeviceManagementViewModel();
                CurrentView = new DeviceManagementView { DataContext = vm };
                CurrentPageTitle = "QUẢN LÝ THIẾT BỊ & TÀI SẢN";
            });

            // 5. Lịch học
            OpenScheduleCommand = new RelayCommand<object>((p) =>
            {
                var vm = new ScheduleViewModel();
                CurrentView = new ScheduleView { DataContext = vm };
                CurrentPageTitle = "THỜI KHÓA BIỂU & LỊCH HỌC";
            });

            // 6. Lịch thi
            OpenExamScheduleCommand = new RelayCommand<object>((p) =>
            {
                var vm = new ExamScheduleViewModel();
                CurrentView = new ExamScheduleView { DataContext = vm };
                CurrentPageTitle = "QUẢN LÝ LỊCH THI";
            });

            // 7. Duyệt yêu cầu
            ApproveRequestCommand = new RelayCommand<object>((p) =>
            {
                var vm = new RequestApprovalViewModel();
                CurrentView = new RequestApprovalView { DataContext = vm };
                CurrentPageTitle = "DUYỆT YÊU CẦU & BÁO CÁO";
            });

            // 8. Phân quyền
            OpenRolesCommand = new RelayCommand<object>((p) =>
            {
                var vm = new RoleManagementViewModel();
                CurrentView = new RoleManagementView { DataContext = vm };
                CurrentPageTitle = "PHÂN QUYỀN HỆ THỐNG";
            });

            // 9. Sao lưu
            BackupCommand = new RelayCommand<object>((p) =>
            {
                var vm = new BackupViewModel();
                CurrentView = new BackupView { DataContext = vm };
                CurrentPageTitle = "SAO LƯU & KHÔI PHỤC DỮ LIỆU";
            });

            // 10. Cấu hình thông báo
            ConfigureNotificationsCommand = new RelayCommand<object>((p) =>
            {
                var vm = new NotificationConfigViewModel();
                CurrentView = new NotificationConfigView { DataContext = vm };
                CurrentPageTitle = "CẤU HÌNH THÔNG BÁO";
            });

            // --- CÁC LỆNH HỆ THỐNG ---

            // Đăng xuất
            LogoutCommand = new RelayCommand<Window>((p) =>
            {
                var login = new LoginWindow();
                login.Show();
                p?.Close();
            });

            // Sửa thông tin cá nhân
            OpenEditProfileCommand = new RelayCommand<object>((p) =>
            {
                if (CurrentUser == null) return;
                var vm = new EditProfileViewModel(CurrentUser.Id);
                var win = new EditProfileWindow();
                win.DataContext = vm;
                win.ShowDialog();
                // Sau khi sửa xong có thể load lại user nếu cần
            });
        }

        // ================= METHODS =================

        // Hàm nhận User từ Login

        // Hàm hiển thị trang chủ & Load Dashboard
        private void ShowHome()
        {
            LoadDashboardData(); // Tải số liệu mới nhất
            CurrentView = new AdminHomeView { DataContext = this }; // Binding chính ViewModel này vào View
            CurrentPageTitle = "TỔNG QUAN HỆ THỐNG";
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    // 1. Số liệu thẻ
                    DashboardTotalRooms = context.LectureHalls.Count();
                    DashboardBookingsToday = context.Schedules.Count(s => s.Date == DateTime.Today);
                    DashboardDevicesBroken = context.Devices.Count(d => d.Status == "Hỏng" || d.Status == "Bảo trì");
                    int pendingReq = context.Requests.Count(r => r.Status == "Pending");
                    DashboardBookingsPendingText = $"{pendingReq} Yêu cầu";
                    DashboardUpcomingEvents = context.Exams.Count(e => e.Date >= DateTime.Now && e.Date < DateTime.Now.AddDays(1));

                    // 2. Biểu đồ Tròn (Thiết bị)
                    int goodDev = context.Devices.Count(x => x.Status == "Hoạt động");
                    int badDev = DashboardDevicesBroken;
                    int otherDev = context.Devices.Count() - goodDev - badDev;

                    DevicePieSeries = new SeriesCollection
                    {
                        new PieSeries { Title = "Hoạt động", Values = new ChartValues<int> { goodDev }, DataLabels = true, Fill = System.Windows.Media.Brushes.Green },
                        new PieSeries { Title = "Hỏng/Bảo trì", Values = new ChartValues<int> { badDev }, DataLabels = true, Fill = System.Windows.Media.Brushes.Red },
                        new PieSeries { Title = "Khác", Values = new ChartValues<int> { otherDev }, DataLabels = true, Fill = System.Windows.Media.Brushes.Gray }
                    };

                    // 3. Biểu đồ Cột (Yêu cầu 7 ngày qua)
                    var requestCounts = new ChartValues<int>();
                    var labels = new List<string>();

                    for (int i = 6; i >= 0; i--)
                    {
                        DateTime d = DateTime.Today.AddDays(-i);
                        int count = context.Requests.Count(r => r.CreatedDate.HasValue && r.CreatedDate.Value.Date == d);
                        requestCounts.Add(count);
                        labels.Add(d.ToString("dd/MM"));
                    }

                    RequestColumnSeries = new SeriesCollection
                    {
                        new ColumnSeries
                        {
                            Title = "Số yêu cầu",
                            Values = requestCounts,
                            Fill = System.Windows.Media.Brushes.DodgerBlue
                        }
                    };
                    RequestLabels = labels.ToArray();
                    YFormatter = value => value.ToString("N0");

                    // Cập nhật UI
                    OnPropertyChanged(nameof(DevicePieSeries));
                    OnPropertyChanged(nameof(RequestColumnSeries));
                    OnPropertyChanged(nameof(RequestLabels));
                }
            }
            catch { }
        }
    }
}