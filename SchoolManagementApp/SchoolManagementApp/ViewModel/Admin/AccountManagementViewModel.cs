using SchoolManagementApp.Model;
using SchoolManagementApp.Data;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Controls; // Để dùng PasswordBox
using Microsoft.Win32; // Để xuất Excel
using System.Text;
using System.IO;
using System.Text.RegularExpressions; // Để check Username
using System.Collections.Generic;

namespace SchoolManagementApp.ViewModel
{
    public class AccountManagementViewModel : BaseViewModel
    {
        // --- 1. DANH SÁCH HIỂN THỊ ---
        private ObservableCollection<User> _allUsers = new ObservableCollection<User>();
        private ICollectionView _userView;
        public ICollectionView UserView => _userView;

        // --- 2. ĐIỀU KHIỂN DIALOG (POPUP) ---
        private bool _isDialogOpen;
        public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }

        private string _dialogTitle;
        public string DialogTitle { get => _dialogTitle; set => SetProperty(ref _dialogTitle, value); }

        // Biến cờ để điều khiển giao diện (Hiện/Ẩn ô mật khẩu, Khóa ô Username)
        private bool _isNewUser;
        public bool IsNewUser { get => _isNewUser; set => SetProperty(ref _isNewUser, value); }

        private bool _isUsernameReadOnly;
        public bool IsUsernameReadOnly { get => _isUsernameReadOnly; set => SetProperty(ref _isUsernameReadOnly, value); }

        // --- 3. DỮ LIỆU ĐANG SỬA/THÊM ---
        private User _editingUser;
        public User EditingUser { get => _editingUser; set => SetProperty(ref _editingUser, value); }

        // Biến phụ để binding ComboBox
        private string _selectedRoleForEdit;
        public string SelectedRoleForEdit { get => _selectedRoleForEdit; set => SetProperty(ref _selectedRoleForEdit, value); }

        private string _selectedStatusForEdit;
        public string SelectedStatusForEdit { get => _selectedStatusForEdit; set => SetProperty(ref _selectedStatusForEdit, value); }

        // Nguồn dữ liệu cho ComboBox (QUAN TRỌNG: Phải Public để View thấy)
        public ObservableCollection<string> RoleList { get; } = new ObservableCollection<string> { "Quản trị viên", "Giáo viên", "Sinh viên" };
        public ObservableCollection<string> StatusList { get; } = new ObservableCollection<string> { "Hoạt động", "Bị khóa" };

        // --- 4. BỘ LỌC (FILTER) ---
        private string _searchText;
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) _userView.Refresh(); } }

        // Danh sách cho bộ lọc
        public ObservableCollection<string> FilterRoleList { get; } = new ObservableCollection<string> { "Tất cả vai trò", "Quản trị viên", "Giáo viên", "Sinh viên" };
        public ObservableCollection<string> FilterStatusList { get; } = new ObservableCollection<string> { "Tất cả trạng thái", "Hoạt động", "Bị khóa" };

        private string _selectedRole = "Tất cả vai trò";
        public string SelectedRole { get => _selectedRole; set { if (SetProperty(ref _selectedRole, value)) _userView.Refresh(); } }

        private string _selectedStatus = "Tất cả trạng thái";
        public string SelectedStatus { get => _selectedStatus; set { if (SetProperty(ref _selectedStatus, value)) _userView.Refresh(); } }

        // --- 5. COMMANDS ---
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand ResetPasswordCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        public ICommand ClearFilterCommand { get; set; }

        // ================= CONSTRUCTOR =================
        public AccountManagementViewModel()
        {
            LoadData();
            _userView = CollectionViewSource.GetDefaultView(_allUsers);
            _userView.Filter = FilterPredicate;

            // Lệnh Xóa Lọc
            ClearFilterCommand = new RelayCommand<object>((p) =>
            {
                SearchText = "";
                SelectedRole = "Tất cả vai trò";
                SelectedStatus = "Tất cả trạng thái";
            });

            // Lệnh THÊM MỚI
            AddCommand = new RelayCommand<object>((p) =>
            {
                DialogTitle = "THÊM TÀI KHOẢN MỚI";
                EditingUser = new User { Id = 0, Status = 1 };

                // Gán giá trị mặc định
                SelectedRoleForEdit = "Giáo viên";
                SelectedStatusForEdit = "Hoạt động";

                // Cấu hình giao diện: Cho nhập Username, Hiện ô Password
                IsUsernameReadOnly = false;
                IsNewUser = true;

                IsDialogOpen = true;
            });

            // Lệnh SỬA
            EditCommand = new RelayCommand<User>((u) =>
            {
                if (u == null) return;
                DialogTitle = "CẬP NHẬT THÔNG TIN";

                // Clone dữ liệu
                EditingUser = new User
                {
                    Id = u.Id,
                    DisplayName = u.DisplayName,
                    Username = u.Username,
                    Email = u.Email,
                    RoleId = u.RoleId,
                    RoleName = u.RoleName,
                    Status = u.Status
                };

                SelectedRoleForEdit = u.RoleName;
                SelectedStatusForEdit = (u.Status == 1) ? "Hoạt động" : "Bị khóa";

                // Cấu hình giao diện: Khóa Username, Ẩn ô Password
                IsUsernameReadOnly = true;
                IsNewUser = false;

                IsDialogOpen = true;
            });

            // Lệnh LƯU
            SaveCommand = new RelayCommand<object>((p) => SaveUser(p));

            // Lệnh HỦY (Xóa pass khi hủy)
            CancelCommand = new RelayCommand<object>((p) =>
            {
                if (p is PasswordBox pb) pb.Clear();
                IsDialogOpen = false;
            });

            DeleteCommand = new RelayCommand<User>((u) => DeleteUser(u));
            ResetPasswordCommand = new RelayCommand<User>((u) => ResetPassword(u));
            ExportCommand = new RelayCommand<object>((p) => ExportCsv());
        }

        // ================= METHODS =================

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var roles = context.Roles.ToList();
                    var users = context.Users.ToList();

                    _allUsers.Clear();
                    foreach (var u in users)
                    {
                        var r = roles.FirstOrDefault(x => x.Id == u.RoleId);
                        u.RoleName = r?.RoleName ?? "Unknown";
                        u.StatusDisplay = (u.Status == 1) ? "Hoạt động" : "Bị khóa";
                        _allUsers.Add(u);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private bool FilterPredicate(object obj)
        {
            if (obj is not User u) return false;

            bool roleMatch = (SelectedRole == "Tất cả vai trò") || (u.RoleName == SelectedRole);
            bool statusMatch = (SelectedStatus == "Tất cả trạng thái") || (u.StatusDisplay == SelectedStatus);

            bool textMatch = true;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string k = SearchText.ToLower();
                textMatch = (u.DisplayName?.ToLower().Contains(k) ?? false) ||
                            (u.Username?.ToLower().Contains(k) ?? false) ||
                            (u.Email?.ToLower().Contains(k) ?? false);
            }
            return roleMatch && statusMatch && textMatch;
        }

        private void SaveUser(object parameter)
        {
            // 1. Validate cơ bản
            if (string.IsNullOrWhiteSpace(EditingUser.DisplayName) || string.IsNullOrWhiteSpace(EditingUser.Username))
            {
                MessageBox.Show("Vui lòng nhập Tên hiển thị và Tên đăng nhập.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(SelectedRoleForEdit))
            {
                MessageBox.Show("Vui lòng chọn Vai trò.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Validate Username (Chặn tiếng Việt, dấu cách)
            string pattern = @"^[a-zA-Z0-9_.]+$";
            if (!Regex.IsMatch(EditingUser.Username, pattern))
            {
                MessageBox.Show("Tên đăng nhập KHÔNG được chứa:\n- Tiếng Việt có dấu\n- Khoảng trắng\n- Ký tự đặc biệt (!@#...)\n\nVí dụ hợp lệ: huanrose, admin123", "Sai định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Lấy mật khẩu từ PasswordBox
            string password = null;
            if (parameter is PasswordBox pb) password = pb.Password;

            // Nếu Thêm mới -> Bắt buộc nhập Pass
            if (EditingUser.Id == 0 && string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cho tài khoản mới.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    // Map Role (Tìm ID từ tên)
                    var roleObj = context.Roles.FirstOrDefault(r => r.RoleName == SelectedRoleForEdit);

                    if (roleObj == null)
                    {
                        MessageBox.Show($"Lỗi: Vai trò '{SelectedRoleForEdit}' không tồn tại trong Database.", "Lỗi dữ liệu");
                        return;
                    }

                    int roleId = roleObj.Id;
                    int status = (SelectedStatusForEdit == "Hoạt động") ? 1 : 0;

                    // --- THÊM MỚI ---
                    if (EditingUser.Id == 0)
                    {
                        if (context.Users.Any(u => u.Username == EditingUser.Username))
                        {
                            MessageBox.Show($"Tên đăng nhập '{EditingUser.Username}' đã tồn tại!", "Trùng lặp");
                            return;
                        }

                        var newUser = new User
                        {
                            DisplayName = EditingUser.DisplayName,
                            Username = EditingUser.Username,
                            PasswordHash = password,
                            Email = EditingUser.Email,
                            RoleId = roleId,
                            Status = status
                        };
                        context.Users.Add(newUser);
                        context.SaveChanges();
                    }
                    // --- CẬP NHẬT ---
                    else
                    {
                        var dbUser = context.Users.FirstOrDefault(u => u.Id == EditingUser.Id);
                        if (dbUser != null)
                        {
                            dbUser.DisplayName = EditingUser.DisplayName;
                            dbUser.Email = EditingUser.Email;
                            dbUser.RoleId = roleId;
                            dbUser.Status = status;

                            // (KHÔNG update Username để đảm bảo an toàn)

                            // Chỉ cập nhật pass nếu người dùng có nhập pass mới
                            if (!string.IsNullOrEmpty(password)) dbUser.PasswordHash = password;

                            context.SaveChanges();
                        }
                    }
                }

                IsDialogOpen = false;
                LoadData();
                if (parameter is PasswordBox pwdBox) pwdBox.Clear(); // Xóa pass sau khi lưu
                MessageBox.Show("Lưu thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi lưu Database: \n" + msg, "Lỗi hệ thống");
            }
        }

        private void DeleteUser(User u)
        {
            if (MessageBox.Show($"Xóa tài khoản {u.Username}?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var ctx = new SchoolDbContext())
                    {
                        var item = ctx.Users.FirstOrDefault(x => x.Id == u.Id);
                        if (item != null) { ctx.Users.Remove(item); ctx.SaveChanges(); LoadData(); }
                    }
                }
                catch { MessageBox.Show("Lỗi xóa: Có thể tài khoản này đang có dữ liệu liên quan."); }
            }
        }

        private void ResetPassword(User u)
        {
            if (MessageBox.Show($"Đặt lại mật khẩu của {u.Username} về '123456'?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var ctx = new SchoolDbContext())
                    {
                        var item = ctx.Users.FirstOrDefault(x => x.Id == u.Id);
                        if (item != null) { item.PasswordHash = "123456"; ctx.SaveChanges(); MessageBox.Show("Đã reset thành công!"); }
                    }
                }
                catch { }
            }
        }

        private void ExportCsv()
        {
            try
            {
                var items = UserView?.Cast<User>().ToList() ?? new List<User>();
                if (items.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất."); return; }

                SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV File|*.csv", FileName = $"DanhSachTaiKhoan_{DateTime.Now:yyyyMMdd}.csv" };
                if (sfd.ShowDialog() == true)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("ID,Username,Tên hiển thị,Email,Vai trò,Trạng thái");
                    foreach (var u in items)
                    {
                        string Clean(string s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";
                        sb.AppendLine($"{u.Id},{Clean(u.Username)},{Clean(u.DisplayName)},{Clean(u.Email)},{Clean(u.RoleName)},{Clean(u.StatusDisplay)}");
                    }
                    var utf8WithBom = new UTF8Encoding(true);
                    File.WriteAllText(sfd.FileName, sb.ToString(), utf8WithBom);
                    MessageBox.Show("Xuất file thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
        }
    }
}