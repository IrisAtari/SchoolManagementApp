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
    public class ExamScheduleViewModel : BaseViewModel
    {
        // --- DANH SÁCH DỮ LIỆU ---
        private ObservableCollection<ExamModel> _allExams = new ObservableCollection<ExamModel>();
        private ICollectionView _examView;
        public ICollectionView ExamView => _examView;

        // --- DATA CHO COMBOBOX ---
        public ObservableCollection<User> AvailableSupervisors { get; set; } = new ObservableCollection<User>();
        public ObservableCollection<LectureHall> AvailableRooms { get; set; } = new ObservableCollection<LectureHall>();

        // --- CONTROL DIALOG ---
        private bool _isDialogOpen;
        public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }

        private string _dialogTitle;
        public string DialogTitle { get => _dialogTitle; set => SetProperty(ref _dialogTitle, value); }

        // --- DỮ LIỆU ĐANG SỬA ---
        private ExamModel _editingExam;
        public ExamModel EditingExam { get => _editingExam; set => SetProperty(ref _editingExam, value); }

        // --- BỘ LỌC ---
        private DateTime? _filterDate;
        public DateTime? FilterDate { get => _filterDate; set { if (SetProperty(ref _filterDate, value)) _examView.Refresh(); } }

        private string _searchText;
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) _examView.Refresh(); } }

        // --- COMMANDS ---
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        public ICommand ClearFilterCommand { get; set; }

        public ExamScheduleViewModel()
        {
            LoadData();
            _examView = CollectionViewSource.GetDefaultView(_allExams);
            _examView.Filter = FilterPredicate;

            // 1. Thêm
            AddCommand = new RelayCommand<object>((p) =>
            {
                DialogTitle = "THÊM LỊCH THI MỚI";
                EditingExam = new ExamModel
                {
                    Id = 0,
                    Date = DateTime.Today,
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(9, 30, 0),
                    Status = "Chưa diễn ra"
                };
                IsDialogOpen = true;
            });

            // 2. Sửa
            EditCommand = new RelayCommand<ExamModel>((e) =>
            {
                if (e == null) return;
                DialogTitle = "CHỈNH SỬA LỊCH THI";
                EditingExam = new ExamModel
                {
                    Id = e.Id,
                    Subject = e.Subject,
                    ClassName = e.ClassName,
                    Date = e.Date,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    RoomId = e.RoomId, // string Code
                    SupervisorId = e.SupervisorId,
                    Status = e.Status
                };
                IsDialogOpen = true;
            });

            // 3. Lưu
            SaveCommand = new RelayCommand<object>((p) =>
            {
                if (SaveExam()) IsDialogOpen = false;
            });

            // 4. Hủy / Xóa / Export
            CancelCommand = new RelayCommand<object>((p) => IsDialogOpen = false);
            DeleteCommand = new RelayCommand<ExamModel>((e) => DeleteExam(e));
            ExportCommand = new RelayCommand<object>((p) => ExportCsv());
            ClearFilterCommand = new RelayCommand<object>((p) => { FilterDate = null; SearchText = ""; });
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    // 1. Load Phòng
                    var rooms = context.LectureHalls.ToList();
                    AvailableRooms.Clear();
                    foreach (var r in rooms) AvailableRooms.Add(r);

                    // 2. 🔥 SỬA LỖI: CHỈ LẤY GIÁO VIÊN LÀM GIÁM THỊ 🔥
                    var users = context.Users.ToList();
                    var roles = context.Roles.ToList();

                    // Lọc những ai có Role chứa chữ "Giáo viên" hoặc "Teacher"
                    var teachers = users.Where(u =>
                    {
                        var r = roles.FirstOrDefault(x => x.Id == u.RoleId);
                        return r != null && (r.RoleName.Contains("Giáo viên") || r.RoleName.Contains("Teacher"));
                    }).ToList();

                    AvailableSupervisors.Clear();
                    foreach (var t in teachers) AvailableSupervisors.Add(t); // Chỉ add Giáo viên

                    // 3. Load Lịch thi
                    var exams = context.Exams.OrderByDescending(e => e.Date).ToList();
                    _allExams.Clear();
                    foreach (var e in exams)
                    {
                        var room = rooms.FirstOrDefault(r => r.Code == e.RoomId);
                        var sup = users.FirstOrDefault(u => u.Id == e.SupervisorId); // Tìm trong list gốc (users) để lấy tên
                        e.RoomName = room?.Name ?? e.RoomId;
                        
                        e.SupervisorName = sup?.DisplayName ?? "Chưa phân công";
                        _allExams.Add(e);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private bool FilterPredicate(object obj)
        {
            if (obj is not ExamModel e) return false;

            bool dateMatch = FilterDate == null || (e.Date.Date == FilterDate.Value.Date);
            bool textMatch = true;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string k = SearchText.ToLower();
                textMatch = (e.Subject?.ToLower().Contains(k) ?? false) ||
                            (e.ClassName?.ToLower().Contains(k) ?? false) ||
                            (e.SupervisorName?.ToLower().Contains(k) ?? false);
            }

            return dateMatch && textMatch;
        }

        private bool SaveExam()
        {
            if (string.IsNullOrWhiteSpace(EditingExam.Subject) || string.IsNullOrEmpty(EditingExam.RoomId))
            {
                MessageBox.Show("Vui lòng nhập Môn thi và Phòng thi.");
                return false;
            }
            if (EditingExam.StartTime >= EditingExam.EndTime)
            {
                MessageBox.Show("Giờ kết thúc phải sau Giờ bắt đầu.");
                return false;
            }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    // 🔥 CHECK TRÙNG LỊCH THI 🔥
                    // 1. Trùng phòng
                    var conflictRoom = context.Exams.FirstOrDefault(e =>
                        e.RoomId == EditingExam.RoomId &&
                        e.Date == EditingExam.Date &&
                        e.Id != EditingExam.Id &&
                        ((EditingExam.StartTime < e.EndTime) && (EditingExam.EndTime > e.StartTime)));

                    if (conflictRoom != null)
                    {
                        MessageBox.Show($"TRÙNG PHÒNG!\nPhòng này đang thi môn '{conflictRoom.Subject}'\nKhung giờ: {conflictRoom.StartTime} - {conflictRoom.EndTime}", "Cảnh báo");
                        return false;
                    }

                    // 2. Trùng giám thị (Nếu có chọn giám thị)
                    if (EditingExam.SupervisorId != null)
                    {
                        var conflictSup = context.Exams.FirstOrDefault(e =>
                            e.SupervisorId == EditingExam.SupervisorId &&
                            e.Date == EditingExam.Date &&
                            e.Id != EditingExam.Id &&
                            ((EditingExam.StartTime < e.EndTime) && (EditingExam.EndTime > e.StartTime)));

                        if (conflictSup != null)
                        {
                            MessageBox.Show($"TRÙNG GIÁM THỊ!\nGiám thị này đang coi thi môn '{conflictSup.Subject}'", "Cảnh báo");
                            return false;
                        }
                    }

                    // Lưu DB
                    if (EditingExam.Id == 0)
                    {
                        context.Exams.Add(EditingExam);
                        context.SaveChanges();
                    }
                    else
                    {
                        var dbItem = context.Exams.FirstOrDefault(x => x.Id == EditingExam.Id);
                        if (dbItem != null)
                        {
                            dbItem.Subject = EditingExam.Subject;
                            dbItem.ClassName = EditingExam.ClassName;
                            dbItem.Date = EditingExam.Date;
                            dbItem.StartTime = EditingExam.StartTime;
                            dbItem.EndTime = EditingExam.EndTime;
                            dbItem.RoomId = EditingExam.RoomId;
                            dbItem.SupervisorId = EditingExam.SupervisorId;
                            dbItem.Status = EditingExam.Status;
                            context.SaveChanges();
                        }
                    }
                }
                LoadData();
                return true;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lưu: " + ex.Message); return false; }
        }

        private void DeleteExam(ExamModel e)
        {
            if (MessageBox.Show($"Xóa lịch thi môn {e.Subject}?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var ctx = new SchoolDbContext())
                    {
                        var item = ctx.Exams.FirstOrDefault(x => x.Id == e.Id);
                        if (item != null) { ctx.Exams.Remove(item); ctx.SaveChanges(); LoadData(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
            }
        }

        private void ExportCsv()
        {
            try
            {
                var items = ExamView.Cast<ExamModel>().ToList();
                if (items.Count == 0) { MessageBox.Show("Không có dữ liệu."); return; }

                SaveFileDialog dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"LichThi_{DateTime.Now:yyyyMMdd}.csv" };
                if (dlg.ShowDialog() == true)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Ngày,Bắt đầu,Kết thúc,Môn thi,Lớp,Phòng,Giám thị,Trạng thái");
                    foreach (var i in items)
                    {
                        string Clean(string s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";
                        sb.AppendLine($"{i.Date:dd/MM/yyyy},{i.StartTime},{i.EndTime},{Clean(i.Subject)},{Clean(i.ClassName)},{Clean(i.RoomId)},{Clean(i.SupervisorName)},{Clean(i.Status)}");
                    }
                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất: " + ex.Message); }
        }
    }
}