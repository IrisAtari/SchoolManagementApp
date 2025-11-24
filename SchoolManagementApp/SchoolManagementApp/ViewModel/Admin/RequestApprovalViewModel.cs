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
    public class RequestApprovalViewModel : BaseViewModel
    {
        // --- DANH SÁCH DỮ LIỆU ---
        private ObservableCollection<RequestModel> _allRequests = new ObservableCollection<RequestModel>();
        private ICollectionView _requestView;
        public ICollectionView RequestView => _requestView;

        // --- BỘ LỌC (FILTER) ---
        private string _searchText;
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) _requestView.Refresh(); } }

        // Lọc Trạng thái
        private string _selectedStatus = "Tất cả trạng thái";
        public string SelectedStatus { get => _selectedStatus; set { if (SetProperty(ref _selectedStatus, value)) _requestView.Refresh(); } }

        // Lọc Loại yêu cầu (Mới)
        public ObservableCollection<string> FilterRequestTypes { get; } = new ObservableCollection<string>
        { "Tất cả loại", "Mượn phòng", "Báo hỏng", "Khác" };

        private string _selectedRequestType = "Tất cả loại";
        public string SelectedRequestType
        {
            get => _selectedRequestType;
            set { if (SetProperty(ref _selectedRequestType, value)) _requestView.Refresh(); }
        }

        // --- COMMANDS ---
        public ICommand ApproveCommand { get; set; }
        public ICommand RejectCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        public ICommand RefreshCommand { get; set; }
        public ICommand ClearFilterCommand { get; set; } // Lệnh xóa lọc

        public RequestApprovalViewModel()
        {
            LoadData();
            _requestView = CollectionViewSource.GetDefaultView(_allRequests);
            _requestView.Filter = FilterPredicate;

            // Khởi tạo lệnh Xóa lọc
            ClearFilterCommand = new RelayCommand<object>((p) =>
            {
                SearchText = "";
                SelectedStatus = "Tất cả trạng thái";
                SelectedRequestType = "Tất cả loại";
            });

            ApproveCommand = new RelayCommand<RequestModel>((r) => ProcessRequest(r, "Approved"));
            RejectCommand = new RelayCommand<RequestModel>((r) => ProcessRequest(r, "Rejected"));
            RefreshCommand = new RelayCommand<object>((p) => LoadData());
            ExportCommand = new RelayCommand<object>((p) => ExportCsv());
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var users = context.Users.ToList();
                    var requests = context.Requests.OrderByDescending(r => r.CreatedDate).ToList();

                    _allRequests.Clear();
                    foreach (var req in requests)
                    {
                        var user = users.FirstOrDefault(u => u.Id == req.RequesterId);
                        req.RequesterName = user?.DisplayName ?? "Không xác định";

                        // Chuẩn hóa trạng thái hiển thị
                        if (req.Status == "Pending") req.Status = "Chờ duyệt";
                        else if (req.Status == "Approved") req.Status = "Đã duyệt";
                        else if (req.Status == "Rejected") req.Status = "Từ chối";

                        _allRequests.Add(req);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // 🔥 LOGIC LỌC CHUẨN XÁC 🔥
        private bool FilterPredicate(object obj)
        {
            if (obj is not RequestModel r) return false;

            // 1. Lọc Trạng thái
            bool statusMatch = (SelectedStatus == "Tất cả trạng thái") || (r.Status == SelectedStatus);

            // 2. Lọc Loại yêu cầu
            bool typeMatch = (SelectedRequestType == "Tất cả loại") || (r.RequestType == SelectedRequestType);

            // 3. Lọc Từ khóa
            bool textMatch = true;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string k = SearchText.ToLower();
                textMatch = (r.RequesterName?.ToLower().Contains(k) ?? false) ||
                            (r.Content?.ToLower().Contains(k) ?? false) ||
                            (r.RoomId?.ToLower().Contains(k) ?? false);
            }

            return statusMatch && typeMatch && textMatch;
        }

        private void ProcessRequest(RequestModel req, string newStatusDB)
        {
            if (req == null) return;

            // Chặn xử lý lại nếu không phải đang chờ
            if (req.Status != "Chờ duyệt" && req.Status != "Pending")
            {
                MessageBox.Show("Yêu cầu này đã được xử lý rồi!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string actionName = newStatusDB == "Approved" ? "DUYỆT" : "TỪ CHỐI";
            if (MessageBox.Show($"Bạn có chắc muốn {actionName} yêu cầu này?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new SchoolDbContext())
                    {
                        var dbItem = context.Requests.FirstOrDefault(r => r.Id == req.Id);
                        if (dbItem != null)
                        {
                            dbItem.Status = newStatusDB; // Lưu Approved/Rejected
                            context.SaveChanges();

                            // Cập nhật UI ngay lập tức
                            req.Status = (newStatusDB == "Approved") ? "Đã duyệt" : "Từ chối";
                            _requestView.Refresh();
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }

        private void ExportCsv()

        {

            try

            {

                var items = RequestView.Cast<RequestModel>().ToList();

                if (items.Count == 0) { MessageBox.Show("Không có dữ liệu."); return; }



                SaveFileDialog dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"YeuCau_{DateTime.Now:yyyyMMdd}.csv" };

                if (dlg.ShowDialog() == true)

                {

                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("ID,Người gửi,Loại,Phòng,Nội dung,Ngày gửi,Trạng thái");

                    foreach (var i in items)

                    {

                        string Clean(string s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";

                        sb.AppendLine($"{i.Id},{Clean(i.RequesterName)},{Clean(i.RequestType)},{Clean(i.RoomId)},{Clean(i.Content)},{i.CreatedDate:dd/MM/yyyy HH:mm},{Clean(i.Status)}");

                    }

                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Xuất thành công!");

                }

            }

            catch (Exception ex) { MessageBox.Show("Lỗi xuất: " + ex.Message); }

        }
    }
}