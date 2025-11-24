using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel.Teacher
{
    public class TeacherBookingViewModel : BaseViewModel
    {
        private User _currentUser;

        // --- Dữ liệu để chọn ---
        public ObservableCollection<LectureHall> AvailableRooms { get; set; } = new ObservableCollection<LectureHall>();

        // --- Các biến Binding ---
        private LectureHall _selectedRoom;
        public LectureHall SelectedRoom { get => _selectedRoom; set { _selectedRoom = value; OnPropertyChanged(); } }

        private DateTime _bookingDate = DateTime.Now;
        public DateTime BookingDate { get => _bookingDate; set { _bookingDate = value; OnPropertyChanged(); } }

        private DateTime _startTime = DateTime.Today.AddHours(7); // Mặc định 7h sáng
        public DateTime StartTime { get => _startTime; set { _startTime = value; OnPropertyChanged(); } }

        private DateTime _endTime = DateTime.Today.AddHours(9); // Mặc định 9h sáng
        public DateTime EndTime { get => _endTime; set { _endTime = value; OnPropertyChanged(); } }

        private string _reason;
        public string Reason { get => _reason; set { _reason = value; OnPropertyChanged(); } }

        // --- Command ---
        public ICommand SubmitCommand { get; set; }

        public TeacherBookingViewModel(User user)
        {
            _currentUser = user;
            LoadRooms();
            SubmitCommand = new RelayCommand<object>((p) => SubmitRequest());
        }

        private void LoadRooms()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    // Chỉ lấy phòng đang hoạt động (Trống hoặc Đang sử dụng)
                    var rooms = context.LectureHalls.Where(x => x.Status != "Bảo trì").ToList();
                    AvailableRooms.Clear();
                    foreach (var r in rooms) AvailableRooms.Add(r);
                }
            }
            catch { }
        }

        private void SubmitRequest()
        {
            if (SelectedRoom == null)
            {
                MessageBox.Show("Vui lòng chọn phòng muốn mượn.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Reason))
            {
                MessageBox.Show("Vui lòng nhập lý do mượn phòng.");
                return;
            }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    var req = new RequestModel
                    {
                        RequesterId = _currentUser.Id, // Người gửi là GV đang đăng nhập
                        RoomId = SelectedRoom.Code,               // Phòng được chọn
                        RequestType = "Mượn phòng",
                        CreatedDate = DateTime.Now,
                        Status = "Pending", // Chờ duyệt

                        // Vì Database chưa có cột Ngày mượn/Giờ mượn riêng, ta gộp vào Content
                        Content = $"Ngày: {BookingDate:dd/MM/yyyy}. Giờ: {StartTime:HH:mm}-{EndTime:HH:mm}. Lý do: {Reason}"
                    };

                    context.Requests.Add(req);
                    context.SaveChanges();

                    MessageBox.Show("Đã gửi yêu cầu thành công! Vui lòng chờ Admin duyệt.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Reset form
                    Reason = "";
                    SelectedRoom = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi yêu cầu: " + ex.Message);
            }
        }
    }
}