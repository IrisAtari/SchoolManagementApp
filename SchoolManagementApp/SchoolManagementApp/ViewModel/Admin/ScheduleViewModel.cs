using SchoolManagementApp.Model;
using SchoolManagementApp.Data;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Microsoft.Win32;
using System.Text;
using System.IO;

namespace SchoolManagementApp.ViewModel
{
    public class ScheduleViewModel : BaseViewModel
    {
        // --- DANH SÁCH DỮ LIỆU ---
        private ObservableCollection<ScheduleModel> _allSchedules = new ObservableCollection<ScheduleModel>();
        private ICollectionView _scheduleView;
        public ICollectionView ScheduleView => _scheduleView;

        // --- DATA CHO COMBOBOX (Gợi ý) ---
        public ObservableCollection<User> AvailableTeachers { get; set; } = new ObservableCollection<User>();
        public ObservableCollection<LectureHall> AvailableRooms { get; set; } = new ObservableCollection<LectureHall>();

        // --- ĐIỀU KHIỂN DIALOG ---
        private bool _isDialogOpen;
        public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }

        private string _dialogTitle;
        public string DialogTitle { get => _dialogTitle; set => SetProperty(ref _dialogTitle, value); }

        // --- ĐỐI TƯỢNG ĐANG SỬA ---
        private ScheduleModel _editingSchedule;
        public ScheduleModel EditingSchedule { get => _editingSchedule; set => SetProperty(ref _editingSchedule, value); }

        // --- BỘ LỌC ---
        private DateTime? _filterDate;
        public DateTime? FilterDate { get => _filterDate; set { if (SetProperty(ref _filterDate, value)) _scheduleView.Refresh(); } }

        private string _searchText;
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) _scheduleView.Refresh(); } }

        // --- COMMANDS ---
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        public ICommand ClearFilterCommand { get; set; }

        public ScheduleViewModel()
        {
            LoadData();
            _scheduleView = CollectionViewSource.GetDefaultView(_allSchedules);
            _scheduleView.Filter = FilterPredicate;

            // 1. Mở Dialog THÊM
            // 1. Mở Dialog THÊM
            AddCommand = new RelayCommand<object>((p) =>
            {
                DialogTitle = "THÊM LỊCH HỌC MỚI";

                // 🔥 SỬA ĐOẠN NÀY: Khởi tạo đầy đủ ngày giờ mặc định 🔥
                EditingSchedule = new ScheduleModel
                {
                    Id = 0,
                    Date = DateTime.Today,            // Ngày hôm nay
                    StartTime = new TimeSpan(7, 0, 0), // 7:00 Sáng
                    EndTime = new TimeSpan(9, 0, 0),   // 9:00 Sáng (Có giá trị -> Không bị Null)
                    Status = "Đã lên lịch"
                };

                IsDialogOpen = true;
            });

            // 2. Mở Dialog SỬA
            EditCommand = new RelayCommand<ScheduleModel>((s) =>
            {
                if (s == null) return;
                DialogTitle = "CHỈNH SỬA LỊCH HỌC";
                // Clone dữ liệu
                EditingSchedule = new ScheduleModel
                {
                    Id = s.Id,
                    Subject = s.Subject,
                    ClassName = s.ClassName,
                    Date = s.Date,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    RoomId = s.RoomId,
                    TeacherId = s.TeacherId,
                    Status = s.Status
                };
                IsDialogOpen = true;
            });

            // 3. Lệnh LƯU
            SaveCommand = new RelayCommand<object>((p) =>
            {
                if (SaveSchedule()) IsDialogOpen = false;
            });

            // 4. Hủy / Xóa / Export
            CancelCommand = new RelayCommand<object>((p) => IsDialogOpen = false);
            DeleteCommand = new RelayCommand<ScheduleModel>((s) => DeleteSchedule(s));
            ExportCommand = new RelayCommand<object>((p) => ExportCsv());
            ClearFilterCommand = new RelayCommand<object>((p) => { FilterDate = null; SearchText = ""; });
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    // 1. Load danh sách Phòng
                    var rooms = context.LectureHalls.ToList();
                    AvailableRooms.Clear();
                    foreach (var r in rooms) AvailableRooms.Add(r);

                    // 2. Load danh sách User & Role
                    var users = context.Users.ToList(); // Tải hết user về RAM
                    var roles = context.Roles.ToList(); // Tải hết role về RAM

                    // 🔥 SỬA LỖI TẠI ĐÂY: Lọc Giáo viên bằng C# (LINQ to Objects)
                    // Logic: Tìm User mà Role của họ có tên chứa chữ "Giáo viên" hoặc "Teacher"
                    var teachers = users.Where(u =>
                    {
                        var r = roles.FirstOrDefault(x => x.Id == u.RoleId);
                        return r != null && (r.RoleName.Contains("Giáo viên") || r.RoleName.Contains("Teacher"));
                    }).ToList();

                    AvailableTeachers.Clear();
                    foreach (var t in teachers) AvailableTeachers.Add(t);

                    // 3. Load Lịch học
                    var schedules = context.Schedules.OrderByDescending(s => s.Date).ToList();
                    _allSchedules.Clear();

                    foreach (var s in schedules)
                    {
                        // Map tên Phòng & GV để hiển thị
                        var room = rooms.FirstOrDefault(r => r.Code == s.RoomId);
                        var teacher = users.FirstOrDefault(u => u.Id == s.TeacherId);

                        s.RoomName = room?.Name ?? s.RoomId;
                        s.TeacherName = teacher?.DisplayName ?? "Chưa phân công";

                        _allSchedules.Add(s);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private bool FilterPredicate(object obj)
        {
            if (obj is not ScheduleModel s) return false;

            // Lọc theo ngày (nếu có chọn)
            bool dateMatch = FilterDate == null || (s.Date.HasValue && s.Date.Value.Date == FilterDate.Value.Date);

            // Lọc theo từ khóa
            bool textMatch = true;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string k = SearchText.ToLower();
                textMatch = (s.Subject?.ToLower().Contains(k) ?? false) ||
                            (s.ClassName?.ToLower().Contains(k) ?? false) ||
                            (s.TeacherName?.ToLower().Contains(k) ?? false) ||
                            (s.RoomName?.ToLower().Contains(k) ?? false);
            }

            return dateMatch && textMatch;
        }

        private bool SaveSchedule()
        {
            // 1. Validate cơ bản
            if (string.IsNullOrWhiteSpace(EditingSchedule.Subject) || string.IsNullOrEmpty(EditingSchedule.RoomId))
            {
                MessageBox.Show("Vui lòng nhập Môn học và chọn Phòng.");
                return false;
            }
            if (EditingSchedule.StartTime >= EditingSchedule.EndTime)
            {
                MessageBox.Show("Giờ kết thúc phải lớn hơn Giờ bắt đầu.");
                return false;
            }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    // 🔥🔥 2. CHECK TRÙNG LỊCH (CONFLICT CHECK) 🔥🔥
                    // Logic: Cùng Phòng + Cùng Ngày + Thời gian chồng lấn
                    var conflict = context.Schedules.FirstOrDefault(s =>
                        s.RoomId == EditingSchedule.RoomId &&       // Cùng phòng
                        s.Date == EditingSchedule.Date &&           // Cùng ngày
                        s.Id != EditingSchedule.Id &&               // (Trừ chính nó ra khi sửa)
                        (
                            (EditingSchedule.StartTime >= s.StartTime && EditingSchedule.StartTime < s.EndTime) || // Bắt đầu nằm giữa lịch cũ
                            (EditingSchedule.EndTime > s.StartTime && EditingSchedule.EndTime <= s.EndTime) ||     // Kết thúc nằm giữa lịch cũ
                            (EditingSchedule.StartTime <= s.StartTime && EditingSchedule.EndTime >= s.EndTime)     // Bao trùm lịch cũ
                        )
                    );

                    if (conflict != null)
                    {
                        MessageBox.Show($"TRÙNG LỊCH!\nPhòng này đã có lớp '{conflict.Subject}'\nThời gian: {conflict.StartTime} - {conflict.EndTime}",
                                        "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }

                    // 3. Lưu vào DB
                    if (EditingSchedule.Id == 0)
                    {
                        context.Schedules.Add(EditingSchedule);
                        context.SaveChanges();
                    }
                    else
                    {
                        var dbItem = context.Schedules.FirstOrDefault(x => x.Id == EditingSchedule.Id);
                        if (dbItem != null)
                        {
                            dbItem.Subject = EditingSchedule.Subject;
                            dbItem.ClassName = EditingSchedule.ClassName;
                            dbItem.Date = EditingSchedule.Date;
                            dbItem.StartTime = EditingSchedule.StartTime;
                            dbItem.EndTime = EditingSchedule.EndTime;
                            dbItem.RoomId = EditingSchedule.RoomId;
                            dbItem.TeacherId = EditingSchedule.TeacherId;
                            dbItem.Status = EditingSchedule.Status;
                            context.SaveChanges();
                        }
                    }
                }
                LoadData(); // Refresh lại để cập nhật tên GV/Phòng
                return true;
            }
            catch (Exception ex)
            {
                // 🔥 CODE "BẮT BỆNH": Hiện chi tiết lỗi sâu bên trong
                var errorMsg = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMsg += "\n\nChi tiết lỗi (Inner): " + ex.InnerException.Message;
                }
                MessageBox.Show("Lỗi lưu: " + errorMsg, "Toang rồi!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void DeleteSchedule(ScheduleModel s)
        {
            if (MessageBox.Show($"Xóa lịch học môn {s.Subject}?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var ctx = new SchoolDbContext())
                    {
                        var item = ctx.Schedules.FirstOrDefault(x => x.Id == s.Id);
                        if (item != null) { ctx.Schedules.Remove(item); ctx.SaveChanges(); LoadData(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
            }
        }

        private void ExportCsv()
        {
            try
            {
                // Lấy danh sách đang hiển thị (đã lọc)
                var items = ScheduleView.Cast<ScheduleModel>().ToList();
                if (items.Count == 0) { MessageBox.Show("Không có dữ liệu."); return; }

                SaveFileDialog dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"LichHoc_{DateTime.Now:yyyyMMdd}.csv" };
                if (dlg.ShowDialog() == true)
                {
                    StringBuilder sb = new StringBuilder();
                    // Header
                    sb.AppendLine("Ngày,Bắt đầu,Kết thúc,Môn học,Lớp,Phòng,Giáo viên,Trạng thái");

                    foreach (var i in items)
                    {
                        string Clean(string s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";

                        sb.AppendLine($"{i.Date:dd/MM/yyyy},{i.StartTime},{i.EndTime},{Clean(i.Subject)},{Clean(i.ClassName)},{Clean(i.RoomName)},{Clean(i.TeacherName)},{Clean(i.Status)}");
                    }

                    // Ghi file UTF-8
                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất file thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
        }
    }
}