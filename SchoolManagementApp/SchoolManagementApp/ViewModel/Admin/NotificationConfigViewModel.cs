using SchoolManagementApp.Model;
using SchoolManagementApp.Data;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel
{
    public class NotificationConfigViewModel : BaseViewModel
    {
        // --- CẤU HÌNH (Giả lập lưu cài đặt) ---
        private bool _enableEmail;
        public bool EnableEmail { get => _enableEmail; set => SetProperty(ref _enableEmail, value); }

        private bool _enableSMS;
        public bool EnableSMS { get => _enableSMS; set => SetProperty(ref _enableSMS, value); }

        // --- GỬI THÔNG BÁO ---
        private string _msgTitle;
        public string MsgTitle { get => _msgTitle; set => SetProperty(ref _msgTitle, value); }

        private string _msgContent;
        public string MsgContent { get => _msgContent; set => SetProperty(ref _msgContent, value); }

        private string _selectedTarget = "Tất cả";
        public string SelectedTarget { get => _selectedTarget; set => SetProperty(ref _selectedTarget, value); }

        // Danh sách lịch sử
        public ObservableCollection<NotificationModel> HistoryList { get; set; } = new ObservableCollection<NotificationModel>();

        // Commands
        public ICommand SaveConfigCommand { get; set; }
        public ICommand SendNotificationCommand { get; set; }

        public NotificationConfigViewModel()
        {
            // Mặc định bật hết
            EnableEmail = true;
            EnableSMS = false;
            LoadHistory();

            SaveConfigCommand = new RelayCommand<object>((p) =>
            {
                MessageBox.Show($"Đã lưu cấu hình!\nEmail: {(EnableEmail ? "Bật" : "Tắt")}\nSMS: {(EnableSMS ? "Bật" : "Tắt")}", "Thông báo");
            });

            SendNotificationCommand = new RelayCommand<object>((p) => SendNotification());
        }

        private void LoadHistory()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var list = context.Notifications.OrderByDescending(n => n.CreatedDate).ToList();
                    HistoryList.Clear();
                    foreach (var item in list) HistoryList.Add(item);
                }
            }
            catch { }
        }

        private void SendNotification()
        {
            if (string.IsNullOrWhiteSpace(MsgTitle) || string.IsNullOrWhiteSpace(MsgContent))
            {
                MessageBox.Show("Vui lòng nhập tiêu đề và nội dung.");
                return;
            }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    var noti = new NotificationModel
                    {
                        Title = MsgTitle,
                        Content = MsgContent,
                        TargetRole = SelectedTarget,
                        CreatedDate = DateTime.Now,
                        IsSent = true
                    };
                    context.Notifications.Add(noti);
                    context.SaveChanges();

                    // Cập nhật UI
                    HistoryList.Insert(0, noti);
                    MsgTitle = "";
                    MsgContent = "";
                    MessageBox.Show("Đã gửi thông báo thành công đến toàn hệ thống!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi gửi: " + ex.Message); }
        }
    }
}