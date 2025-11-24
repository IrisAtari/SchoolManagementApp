using Microsoft.Win32;
using Microsoft.Data.SqlClient;
using SchoolManagementApp.ViewModel;
using System;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel
{
    public class BackupViewModel : BaseViewModel
    {
        // Chuỗi kết nối (Lấy từ App.config hoặc hardcode tạm để test)
        private string _connectionString = "Server=.\\SQLEXPRESS;Database=SchoolManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public ICommand BackupCommand { get; set; }
        public ICommand RestoreCommand { get; set; }

        public BackupViewModel()
        {
            BackupCommand = new RelayCommand<object>((p) =>
            {
                SaveFileDialog dlg = new SaveFileDialog { Filter = "SQL Backup (*.bak)|*.bak", FileName = $"Backup_{DateTime.Now:yyyyMMdd_HHmm}.bak", InitialDirectory = @"C:\" };
                if (dlg.ShowDialog() == true)
                {
                    ExecuteSql($"BACKUP DATABASE [SchoolManagementDB] TO DISK = '{dlg.FileName}'");
                    MessageBox.Show("Sao lưu dữ liệu thành công!", "Thông báo");
                }
            });

            RestoreCommand = new RelayCommand<object>((p) =>
            {
                OpenFileDialog dlg = new OpenFileDialog { Filter = "SQL Backup (*.bak)|*.bak" };
                if (dlg.ShowDialog() == true)
                {
                    if (MessageBox.Show("CẢNH BÁO: Khôi phục dữ liệu sẽ ghi đè toàn bộ dữ liệu hiện tại.\nBạn có chắc chắn không?", "Cảnh báo nguy hiểm", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        // Kỹ thuật: Chuyển sang Master để đá văng các kết nối khác đang dùng DB
                        string restoreSql = $@"
                            USE master;
                            ALTER DATABASE [SchoolManagementDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                            RESTORE DATABASE [SchoolManagementDB] FROM DISK = '{dlg.FileName}' WITH REPLACE;
                            ALTER DATABASE [SchoolManagementDB] SET MULTI_USER;";

                        ExecuteSql(restoreSql, isMaster: true);
                        MessageBox.Show("Khôi phục dữ liệu thành công! Vui lòng khởi động lại ứng dụng.");
                        var currentExecutablePath = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;

                        // 2. Ra lệnh mở nó lên (Chạy lại từ đầu)
                        System.Diagnostics.Process.Start(currentExecutablePath);

                        // 3. Tắt chương trình hiện tại đi
                        Application.Current.Shutdown();
                    }
                }
            });
        }

        private void ExecuteSql(string sql, bool isMaster = false)
        {
            try
            {
                // Nếu lệnh cần chạy ở Master (như Restore), ta đổi chuỗi kết nối
                string connStr = isMaster ? _connectionString.Replace("SchoolManagementDB", "master") : _connectionString;

                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}