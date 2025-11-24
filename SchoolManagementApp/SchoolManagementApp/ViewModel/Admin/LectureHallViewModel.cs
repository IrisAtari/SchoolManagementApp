using Microsoft.Win32;
using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.IO;
using System.Text;

namespace SchoolManagementApp.ViewModel
{
    public class LectureHallViewModel : BaseViewModel
    {
        // --- DANH SÁCH HIỂN THỊ ---
        private ObservableCollection<LectureHall> _allHalls = new ObservableCollection<LectureHall>();
        private ICollectionView _hallsView;
        public ICollectionView LectureHallView => _hallsView;

        // --- BIẾN ĐIỀU KHIỂN DIALOG ---
        private bool _isDialogOpen;
        public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }

        private string _dialogTitle;
        public string DialogTitle { get => _dialogTitle; set => SetProperty(ref _dialogTitle, value); }

        // --- DỮ LIỆU ĐANG SỬA ---
        private LectureHall _editingHall;
        public LectureHall EditingHall
        {
            get => _editingHall;
            set => SetProperty(ref _editingHall, value);
        }

        private string _inputCapacity;
        public string InputCapacity
        {
            get => _inputCapacity;
            set => SetProperty(ref _inputCapacity, value);
        }

        // --- BỘ LỌC (FILTER) ---
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    _hallsView.Refresh(); // Gõ chữ là lọc ngay
            }
        }

        private string _selectedStatus = "Tất cả";
        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (SetProperty(ref _selectedStatus, value))
                    _hallsView.Refresh(); // Chọn trạng thái là lọc ngay
            }
        }

        // --- COMMANDS ---
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        public ICommand ClearFilterCommand { get; set; } // Lệnh xóa lọc

        // ================= CONSTRUCTOR =================
        public LectureHallViewModel()
        {
            LoadData();
            _hallsView = CollectionViewSource.GetDefaultView(_allHalls);
            _hallsView.Filter = FilterPredicate;

            // 1. Lệnh Thêm
            AddCommand = new RelayCommand<object>((p) =>
            {
                DialogTitle = "THÊM GIẢNG ĐƯỜNG MỚI";
                EditingHall = new LectureHall { Id = 0, Status = "Trống" };
                InputCapacity = "50";
                GenerateNewHallCode(); // Tự động sinh mã
                IsDialogOpen = true;
            });

            // 2. Lệnh Sửa
            EditCommand = new RelayCommand<LectureHall>((h) =>
            {
                if (h == null) return;
                DialogTitle = "CHỈNH SỬA THÔNG TIN";
                EditingHall = new LectureHall
                {
                    Id = h.Id,
                    Code = h.Code,
                    Name = h.Name,
                    Capacity = h.Capacity,
                    Status = h.Status,
                    Location = h.Location
                };
                InputCapacity = h.Capacity.ToString();
                IsDialogOpen = true;
            });

            // 3. Lệnh Lưu
            SaveCommand = new RelayCommand<object>((p) =>
            {
                if (SaveHall()) IsDialogOpen = false;
            });

            // 4. Lệnh Hủy
            CancelCommand = new RelayCommand<object>((p) => IsDialogOpen = false);

            // 5. Xóa Lọc
            ClearFilterCommand = new RelayCommand<object>((p) =>
            {
                SearchText = "";
                SelectedStatus = "Tất cả";
            });

            DeleteCommand = new RelayCommand<LectureHall>((h) => DeleteHall(h));
            ExportCommand = new RelayCommand<object>((p) => ExportCsv());
        }

        // ================= METHODS =================

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var data = context.LectureHalls.ToList();
                    _allHalls.Clear();
                    foreach (var item in data) _allHalls.Add(item);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private bool FilterPredicate(object obj)
        {
            if (obj is not LectureHall h) return false;

            bool statusMatch = (SelectedStatus == "Tất cả") || (h.Status == SelectedStatus);
            bool textMatch = true;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string k = SearchText.ToLower();
                textMatch = (h.Code?.ToLower().Contains(k) ?? false) ||
                            (h.Name?.ToLower().Contains(k) ?? false) ||
                            (h.Location?.ToLower().Contains(k) ?? false);
            }
            return statusMatch && textMatch;
        }

        private void GenerateNewHallCode()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var codes = context.LectureHalls.Select(x => x.Code).ToList();
                    int max = 0;
                    foreach (var c in codes)
                    {
                        var numPart = new string(c.Where(char.IsDigit).ToArray());
                        if (int.TryParse(numPart, out int n)) if (n > max) max = n;
                    }
                    EditingHall.Code = "PH" + (max + 1).ToString("D3");
                }
            }
            catch { EditingHall.Code = "PH001"; }
        }

        private bool SaveHall()
        {
            if (string.IsNullOrWhiteSpace(EditingHall.Name))
            {
                MessageBox.Show("Vui lòng nhập tên giảng đường.");
                return false;
            }

            if (int.TryParse(InputCapacity, out int cap)) EditingHall.Capacity = cap;
            else EditingHall.Capacity = 0;

            try
            {
                using (var context = new SchoolDbContext())
                {
                    // Thêm mới
                    if (EditingHall.Id == 0)
                    {
                        if (context.LectureHalls.Any(x => x.Code == EditingHall.Code))
                        {
                            MessageBox.Show("Mã phòng đã tồn tại!");
                            return false;
                        }
                        context.LectureHalls.Add(EditingHall);
                        context.SaveChanges();
                        _allHalls.Add(EditingHall);
                    }
                    // Cập nhật
                    else
                    {
                        var item = context.LectureHalls.FirstOrDefault(x => x.Id == EditingHall.Id);
                        if (item != null)
                        {
                            item.Name = EditingHall.Name;
                            item.Capacity = EditingHall.Capacity;
                            item.Location = EditingHall.Location;
                            item.Status = EditingHall.Status;
                            context.SaveChanges();

                            // Cập nhật UI
                            var uiItem = _allHalls.FirstOrDefault(x => x.Id == EditingHall.Id);
                            if (uiItem != null)
                            {
                                uiItem.Name = EditingHall.Name;
                                uiItem.Capacity = EditingHall.Capacity;
                                uiItem.Location = EditingHall.Location;
                                uiItem.Status = EditingHall.Status;
                            }
                        }
                    }
                }
                _hallsView.Refresh();
                return true;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lưu: " + ex.Message); return false; }
        }

        private void DeleteHall(LectureHall h)
        {
            if (MessageBox.Show($"Xóa phòng {h.Name}?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var ctx = new SchoolDbContext())
                    {
                        var item = ctx.LectureHalls.FirstOrDefault(x => x.Id == h.Id);
                        if (item != null) { ctx.LectureHalls.Remove(item); ctx.SaveChanges(); _allHalls.Remove(h); }
                    }
                }
                catch { MessageBox.Show("Không thể xóa phòng đang được sử dụng trong lịch học/lịch thi."); }
            }
        }

        private void ExportCsv()
        {
            try
            {
                var items = _hallsView.Cast<LectureHall>().ToList();
                if (items.Count == 0) { MessageBox.Show("Không có dữ liệu."); return; }

                SaveFileDialog dlg = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = $"GiangDuong_{DateTime.Now:yyyyMMdd}.csv" };
                if (dlg.ShowDialog() == true)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Mã phòng,Tên phòng,Sức chứa,Vị trí,Trạng thái");
                    foreach (var i in items)
                    {
                        string Clean(string s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";
                        sb.AppendLine($"{Clean(i.Code)},{Clean(i.Name)},{i.Capacity},{Clean(i.Location)},{Clean(i.Status)}");
                    }
                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
        }
    }
}