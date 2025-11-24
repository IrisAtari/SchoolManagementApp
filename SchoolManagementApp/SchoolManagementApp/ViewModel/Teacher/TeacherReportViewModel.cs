using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel.Teacher
{
    public class TeacherReportViewModel : BaseViewModel
    {
        private User _currentUser;

        // --- Dữ liệu danh sách ---
        public ObservableCollection<LectureHall> AvailableRooms { get; set; } = new ObservableCollection<LectureHall>();
        public ObservableCollection<DeviceModel> AvailableDevices { get; set; } = new ObservableCollection<DeviceModel>();

        // --- Biến Binding ---
        private LectureHall _selectedRoom;
        public LectureHall SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                OnPropertyChanged();
                // 🔥 LOGIC THÔNG MINH: Chọn phòng xong -> Tự tải thiết bị của phòng đó
                LoadDevicesByRoom();
            }
        }

        private DeviceModel _selectedDevice;
        public DeviceModel SelectedDevice { get => _selectedDevice; set { _selectedDevice = value; OnPropertyChanged(); } }

        private string _description;
        public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }

        public ICommand SubmitCommand { get; set; }

        public TeacherReportViewModel(User user)
        {
            _currentUser = user;
            LoadRooms();
            SubmitCommand = new RelayCommand<object>((p) => SubmitReport());
        }

        private void LoadRooms()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var rooms = context.LectureHalls.ToList();
                    AvailableRooms.Clear();
                    foreach (var r in rooms) AvailableRooms.Add(r);
                }
            }
            catch { }
        }

        private void LoadDevicesByRoom()
        {
            if (SelectedRoom == null) return;

            try
            {
                using (var context = new SchoolDbContext())
                {
                    // Tìm thiết bị có Location trùng với Tên phòng (Hoặc Mã phòng tùy dữ liệu bạn nhập)
                    // Lưu ý: Ở phần Quản lý thiết bị, ta nhập Vị trí là chuỗi (VD: "Phòng A101")
                    // Nên ở đây ta so sánh chuỗi tương đối

                    var devices = context.Devices
                                  .Where(d => d.Location.Contains(SelectedRoom.Name) || d.Location.Contains(SelectedRoom.Code))
                                  .ToList();

                    AvailableDevices.Clear();
                    foreach (var d in devices) AvailableDevices.Add(d);

                    // Thêm lựa chọn "Khác" nếu thiết bị không có trong danh sách
                    AvailableDevices.Add(new DeviceModel { Name = "Thiết bị khác / Cơ sở vật chất chung" });
                }
            }
            catch { }
        }

        private void SubmitReport()
        {
            if (SelectedRoom == null) { MessageBox.Show("Vui lòng chọn phòng."); return; }
            if (string.IsNullOrWhiteSpace(Description)) { MessageBox.Show("Vui lòng mô tả tình trạng hư hỏng."); return; }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    string deviceName = SelectedDevice != null ? SelectedDevice.Name : "Không xác định";

                    var req = new RequestModel
                    {
                        RequesterId = _currentUser.Id,
                        RoomId = SelectedRoom.Code,
                        RequestType = "Báo hỏng", // Loại yêu cầu
                        CreatedDate = DateTime.Now,
                        Status = "Pending",

                        // Ghi gộp thông tin vào cột Content
                        Content = $"Thiết bị: {deviceName}. Mô tả lỗi: {Description}"
                    };

                    context.Requests.Add(req);
                    context.SaveChanges();

                    MessageBox.Show("Đã gửi báo cáo sự cố thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Reset form
                    Description = "";
                    SelectedDevice = null;
                    SelectedRoom = null;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi gửi báo cáo: " + ex.Message); }
        }
    }
}