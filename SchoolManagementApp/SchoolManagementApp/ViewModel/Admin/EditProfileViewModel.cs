using System;
using System.IO; // Dùng để xử lý file ảnh
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using System.Collections.Generic; // Để dùng List khi đóng cửa sổ

namespace SchoolManagementApp.ViewModel
{
    public class EditProfileViewModel : BaseViewModel
    {
        private int _currentUserId;
        private string _tempAvatarPath; // Lưu tạm đường dẫn ảnh mới chọn

        private User _currentUser;
        public User CurrentUser
        {
            get => _currentUser;
            set { SetProperty(ref _currentUser, value); }
        }

        private ImageSource _avatarSource;
        public ImageSource AvatarSource
        {
            get => _avatarSource;
            set { SetProperty(ref _avatarSource, value); }
        }

        // Mật khẩu
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }

        public ICommand SaveProfileCommand { get; set; }
        public ICommand ChangePasswordCommand { get; set; }
        public ICommand ChangeAvatarCommand { get; set; }
        public ICommand CloseCommand { get; set; }

        public EditProfileViewModel(int userId)
        {
            _currentUserId = userId;
            LoadDataFromDB();

            SaveProfileCommand = new RelayCommand<object>(_ => SaveProfile());
            ChangePasswordCommand = new RelayCommand<object>(_ => ChangePassword());
            ChangeAvatarCommand = new RelayCommand<object>(_ => ChangeAvatar());
            CloseCommand = new RelayCommand<Window>((w) => w?.Close());
        }

        // Constructor mặc định
        public EditProfileViewModel() { }

        private void LoadDataFromDB()
        {
            using (var context = new SchoolDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == _currentUserId);
                if (user != null)
                {
                    // Clone dữ liệu
                    CurrentUser = new User
                    {
                        Id = user.Id,
                        Username = user.Username,
                        DisplayName = user.DisplayName,
                        Email = user.Email,
                        Role = "Admin",
                        AvatarPath = user.AvatarPath
                    };

                    // Load ảnh từ đường dẫn (nếu có)
                    if (!string.IsNullOrEmpty(user.AvatarPath) && File.Exists(user.AvatarPath))
                    {
                        try
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad; // Để không khóa file
                            bitmap.UriSource = new Uri(user.AvatarPath);
                            bitmap.EndInit();
                            AvatarSource = bitmap;
                        }
                        catch { /* Bỏ qua lỗi ảnh lỗi */ }
                    }
                }
            }
        }

        private void ChangeAvatar()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _tempAvatarPath = dlg.FileName; // Lưu tạm đường dẫn

                    // Hiển thị xem trước
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(dlg.FileName);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    AvatarSource = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đọc file ảnh: " + ex.Message, "Lỗi");
                }
            }
        }

        private void SaveProfile()
        {
            if (CurrentUser == null) return;

            using (var context = new SchoolDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == _currentUserId);
                if (user != null)
                {
                    // 1. Cập nhật thông tin cơ bản (Bao gồm cả Username)
                    user.DisplayName = CurrentUser.DisplayName;
                    user.Email = CurrentUser.Email;
                    user.Username = CurrentUser.Username; // Lưu tên đăng nhập mới

                    // 2. Xử lý lưu ảnh Avatar (nếu có chọn ảnh mới)
                    if (!string.IsNullOrEmpty(_tempAvatarPath))
                    {
                        // Tạo thư mục Avatars trong thư mục chạy của ứng dụng
                        string appPath = AppDomain.CurrentDomain.BaseDirectory;
                        string avatarFolder = Path.Combine(appPath, "Avatars");

                        if (!Directory.Exists(avatarFolder))
                            Directory.CreateDirectory(avatarFolder);

                        // Tạo tên file duy nhất (để tránh trùng)
                        string fileName = $"Avatar_{user.Id}_{DateTime.Now.Ticks}{Path.GetExtension(_tempAvatarPath)}";
                        string destPath = Path.Combine(avatarFolder, fileName);

                        // Copy file
                        File.Copy(_tempAvatarPath, destPath, true);

                        // Lưu đường dẫn vào DB
                        user.AvatarPath = destPath;
                    }

                    context.SaveChanges(); // LƯU XUỐNG SQL

                    MessageBox.Show("Đã cập nhật thông tin và Avatar thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void ChangePassword()
        {
            if (NewPassword != ConfirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi");
                return;
            }

            using (var context = new SchoolDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == _currentUserId);
                if (user != null)
                {
                    // Kiểm tra mật khẩu cũ
                    if (user.PasswordHash != CurrentPassword)
                    {
                        MessageBox.Show("Mật khẩu hiện tại không đúng.", "Lỗi");
                        return;
                    }

                    // Lưu mật khẩu mới
                    user.PasswordHash = NewPassword;
                    context.SaveChanges();

                    MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                    // --- LOGIC ĐĂNG XUẤT & CHUYỂN VỀ LOGIN ---
                    PerformLogout();
                }
            }
        }

        private void PerformLogout()
        {
            // 1. Mở màn hình đăng nhập mới
            var loginWindow = new SchoolManagementApp.View.LoginWindow();
            loginWindow.Show();

            // 2. Đóng tất cả các cửa sổ khác (Bao gồm EditProfileWindow và MainWindow)
            // Lưu danh sách cửa sổ cần đóng vào List trước để tránh lỗi "Collection modified"
            var windowsToClose = new List<Window>();

            foreach (Window w in Application.Current.Windows)
            {
                if (w != loginWindow) // Không đóng cửa sổ Login vừa mở
                {
                    windowsToClose.Add(w);
                }
            }

            // Thực hiện đóng
            foreach (var w in windowsToClose)
            {
                w.Close();
            }
        }
    }
}