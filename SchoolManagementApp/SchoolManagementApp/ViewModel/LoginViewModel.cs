using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using SchoolManagementApp.View;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SchoolManagementApp.ViewModel;
using SchoolManagementApp.ViewModel.Teacher;
// Dùng BaseViewModel từ namespace này

namespace SchoolManagementApp.ViewModel
{
    public class LoginViewModel : BaseViewModel
    {
        // --- Thuộc tính Binding ---
        private string _username;
        public string Username { get => _username; set { _username = value; OnPropertyChanged(); } }

        private string _password;
        public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }

        private bool _isLoginFail;
        public bool IsLoginFail { get => _isLoginFail; set { _isLoginFail = value; OnPropertyChanged(); } }

        // --- Commands ---
        public ICommand LoginCommand { get; set; }
        public ICommand CloseCommand { get; set; }

        // --- Constructor ---
        public LoginViewModel()
        {
            LoginCommand = new RelayCommand<Window>((w) => Login(w));
            CloseCommand = new RelayCommand<Window>((w) => w?.Close());
        }

        // --- Hàm xử lý đăng nhập ---
        private void Login(Window currentWindow)
        {
            // 1. Kiểm tra nhập liệu
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                IsLoginFail = true;
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    // 2. Tìm User trong Database
                    // Lưu ý: PasswordHash nên mã hóa, ở đây tạm thời so sánh chuỗi trần
                    var user = context.Users.FirstOrDefault(x => x.Username == Username && x.PasswordHash == Password);

                    if (user != null)
                    {
                        IsLoginFail = false;

                        // 3. Tìm Vai trò của User này (Dựa vào RoleId)
                        var role = context.Roles.FirstOrDefault(r => r.Id == user.RoleId);

                        if (role == null)
                        {
                            MessageBox.Show("Tài khoản này chưa được phân quyền (Role không tồn tại)!");
                            return;
                        }

                        // Lấy tên vai trò (Xóa khoảng trắng thừa nếu có)
                        string roleName = role.RoleName.Trim();
                        user.Role = roleName; // Gán vào user để hiển thị nếu cần

                        // 4. Phân luồng dựa trên TÊN VAI TRÒ (An toàn hơn dùng ID)
                        if (roleName == "Quản trị viên" || roleName == "Admin")
                        {
                            // --- KHU VỰC ADMIN ---
                            var mainVM = new MainViewModel();
                            mainVM.SetCurrentUser(user); // Truyền user sang Main

                            var mainWindow = new MainWindow();
                            mainWindow.DataContext = mainVM;
                            mainWindow.Show();

                            currentWindow.Close(); // Đóng màn hình Login
                        }
                        else if (roleName == "Giáo viên" || roleName == "Teacher")
                        {
                            // --- KHU VỰC GIÁO VIÊN (Đã hoàn thiện kết nối) ---

                            // 1. Khởi tạo ViewModel của Giảng viên
                            var teacherVM = new TeacherMainViewModel();

                            // 2. Truyền User đang đăng nhập sang
                            teacherVM.SetCurrentUser(user);

                            // 3. Mở cửa sổ Giảng viên
                            var teacherWindow = new SchoolManagementApp.View.Teacher.TeacherMainWindow();
                            teacherWindow.DataContext = teacherVM;
                            teacherWindow.Show();

                            // 4. Đóng Login
                            currentWindow.Close();
                        }
                        else if (roleName == "Sinh viên" || roleName == "Student")
                        {
                            // --- KHU VỰC SINH VIÊN (Đã hoàn thiện) ---
                            var studentVM = new SchoolManagementApp.ViewModel.Student.StudentMainViewModel();
                            studentVM.SetCurrentUser(user);

                            var studentWindow = new SchoolManagementApp.View.Student.StudentMainWindow();
                            studentWindow.DataContext = studentVM;
                            studentWindow.Show();

                            currentWindow.Close();
                        }
                        else
                        {
                            MessageBox.Show($"Vai trò '{roleName}' chưa được hỗ trợ đăng nhập.");
                        }
                    }
                    else
                    {
                        IsLoginFail = true;
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiện lỗi chi tiết để dễ sửa nếu mất kết nối SQL
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message + "\n\nHãy kiểm tra file SchoolDbContext.cs", "Lỗi Nghiêm Trọng", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}