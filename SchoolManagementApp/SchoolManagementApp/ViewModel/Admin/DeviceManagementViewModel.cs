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
using System.Collections.Generic;

namespace SchoolManagementApp.ViewModel
{
    public class DeviceManagementViewModel : BaseViewModel
    {
        // --- DANH SÁCH DỮ LIỆU ---
        private ObservableCollection<DeviceModel> _allDevices = new ObservableCollection<DeviceModel>();
        private ICollectionView _devicesView;
        public ICollectionView DevicesView => _devicesView;

        // --- CONTROL DIALOG ---
        private bool _isDialogOpen;
        public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }

        private string _dialogTitle;
        public string DialogTitle { get => _dialogTitle; set => SetProperty(ref _dialogTitle, value); }

        // --- DỮ LIỆU EDIT ---
        private DeviceModel _editingDevice;
        public DeviceModel EditingDevice { get => _editingDevice; set => SetProperty(ref _editingDevice, value); }

        // --- DANH SÁCH GỢI Ý ---
        public ObservableCollection<string> AvailableLocations { get; set; } = new ObservableCollection<string>();

        public ObservableCollection<string> DeviceTypes { get; } = new ObservableCollection<string>
        { "Máy chiếu", "Âm thanh", "Máy tính", "Điều hòa", "Bàn ghế", "Ánh sáng", "Camera", "Khác" };

        // --- BỘ LỌC (FILTER) ---
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { if (SetProperty(ref _searchText, value)) _devicesView.Refresh(); }
        }

        private string _selectedStatus = "Tất cả"; // Mặc định là Tất cả
        public string SelectedStatus
        {
            get => _selectedStatus;
            set { if (SetProperty(ref _selectedStatus, value)) _devicesView.Refresh(); }
        }

        // Danh sách gợi ý trạng thái cho Form Sửa
        public ObservableCollection<string> StatusOptions { get; } = new ObservableCollection<string>
        { "Hoạt động", "Bảo trì", "Hỏng", "Thanh lý" };

        // --- COMMANDS ---
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        public ICommand ClearFilterCommand { get; set; } // <--- Lệnh mới

        public DeviceManagementViewModel()
        {
            LoadData();
            _devicesView = CollectionViewSource.GetDefaultView(_allDevices);
            _devicesView.Filter = FilterPredicate;

            // Lệnh Xóa Lọc
            ClearFilterCommand = new RelayCommand<object>((p) =>
            {
                SearchText = "";
                SelectedStatus = "Tất cả";
            });

            AddCommand = new RelayCommand<object>((p) =>
            {
                DialogTitle = "THÊM THIẾT BỊ MỚI";
                EditingDevice = new DeviceModel { Id = 0, Status = "Hoạt động", Type = "Máy chiếu" };
                IsDialogOpen = true;
            });

            EditCommand = new RelayCommand<DeviceModel>((d) =>
            {
                if (d == null) return;
                DialogTitle = "CẬP NHẬT THIẾT BỊ";
                EditingDevice = new DeviceModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    Type = d.Type,
                    Status = d.Status,
                    Location = d.Location
                };
                IsDialogOpen = true;
            });

            SaveCommand = new RelayCommand<object>((p) => { if (SaveDevice()) IsDialogOpen = false; });
            CancelCommand = new RelayCommand<object>((p) => IsDialogOpen = false);
            DeleteCommand = new RelayCommand<DeviceModel>((d) => DeleteDevice(d));
            ExportCommand = new RelayCommand<object>((p) => ExportCsv());
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var data = context.Devices.ToList();
                    _allDevices.Clear();
                    foreach (var item in data) _allDevices.Add(item);

                    // Load danh sách phòng để gợi ý
                    var rooms = context.LectureHalls.Select(x => x.Name).ToList();
                    AvailableLocations.Clear();
                    foreach (var r in rooms) AvailableLocations.Add(r);
                    if (!AvailableLocations.Contains("Kho thiết bị")) AvailableLocations.Add("Kho thiết bị");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // 🔥 LOGIC LỌC CHUẨN 🔥
        private bool FilterPredicate(object obj)
        {
            if (obj is not DeviceModel d) return false;

            // 1. Lọc Trạng thái (Nếu chọn 'Tất cả' hoặc null thì cho qua)
            bool statusMatch = (SelectedStatus == "Tất cả") || (string.IsNullOrEmpty(SelectedStatus)) || (d.Status == SelectedStatus);

            // 2. Lọc Từ khóa
            bool textMatch = true;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string k = SearchText.ToLower();
                textMatch = (d.Name?.ToLower().Contains(k) ?? false) ||
                            (d.Type?.ToLower().Contains(k) ?? false) ||
                            (d.Location?.ToLower().Contains(k) ?? false);
            }

            return statusMatch && textMatch;
        }

        private bool SaveDevice()
        {
            if (string.IsNullOrWhiteSpace(EditingDevice.Name)) { MessageBox.Show("Nhập tên thiết bị!"); return false; }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    if (EditingDevice.Id == 0)
                    {
                        context.Devices.Add(EditingDevice);
                        context.SaveChanges();
                        _allDevices.Add(EditingDevice);
                    }
                    else
                    {
                        var item = context.Devices.FirstOrDefault(x => x.Id == EditingDevice.Id);
                        if (item != null)
                        {
                            item.Name = EditingDevice.Name; item.Type = EditingDevice.Type;
                            item.Status = EditingDevice.Status; item.Location = EditingDevice.Location;
                            context.SaveChanges();

                            var uiItem = _allDevices.FirstOrDefault(x => x.Id == EditingDevice.Id);
                            if (uiItem != null) { uiItem.Name = EditingDevice.Name; uiItem.Type = EditingDevice.Type; uiItem.Status = EditingDevice.Status; uiItem.Location = EditingDevice.Location; }
                        }
                    }
                }
                _devicesView.Refresh();
                return true;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); return false; }
        }

        private void DeleteDevice(DeviceModel d)
        {
            if (MessageBox.Show($"Xóa thiết bị {d.Name}?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var ctx = new SchoolDbContext()) { var item = ctx.Devices.FirstOrDefault(x => x.Id == d.Id); if (item != null) { ctx.Devices.Remove(item); ctx.SaveChanges(); _allDevices.Remove(d); } }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void ExportCsv()
        {
            try
            {
                var items = _devicesView.Cast<DeviceModel>().ToList();
                if (items.Count == 0) { MessageBox.Show("Không có dữ liệu."); return; }
                SaveFileDialog dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"ThietBi_{DateTime.Now:yyyyMMdd}.csv" };
                if (dlg.ShowDialog() == true)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("ID,Tên,Loại,Vị trí,Trạng thái");
                    foreach (var i in items) sb.AppendLine($"{i.Id},{i.Name},{i.Type},{i.Location},{i.Status}");
                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất thành công!");
                }
            }
            catch { }
        }
    }
}