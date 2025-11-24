using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace SchoolManagementApp.ViewModel.Teacher
{
    public class TeacherRequestsViewModel : BaseViewModel
    {
        private User _currentUser;

        // Danh sách yêu cầu của tôi
        public ObservableCollection<RequestModel> MyRequestList { get; set; } = new ObservableCollection<RequestModel>();

        public TeacherRequestsViewModel(User user)
        {
            _currentUser = user;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    // Lấy các yêu cầu có RequesterId trùng với Id của GV đang đăng nhập
                    // Lưu ý: Trong DB RequesterId là int, nhưng trong Model ta để string để an toàn
                    // Nên ta dùng .ToString() để so sánh hoặc ép kiểu tùy dữ liệu thực tế

                    int userIdStr = _currentUser.Id;

                    var list = context.Requests
                                .Where(r => r.RequesterId == userIdStr)
                                .OrderByDescending(r => r.CreatedDate) // Mới nhất lên đầu
                                .ToList();

                    MyRequestList.Clear();
                    foreach (var req in list)
                    {
                        // Việt hóa trạng thái để hiển thị cho đẹp
                        if (req.Status == "Pending") req.Status = "Chờ duyệt";
                        else if (req.Status == "Approved") req.Status = "Đã duyệt";
                        else if (req.Status == "Rejected") req.Status = "Từ chối";

                        MyRequestList.Add(req);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }
    }
}