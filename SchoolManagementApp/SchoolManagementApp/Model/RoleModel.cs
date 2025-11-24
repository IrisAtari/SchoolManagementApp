using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SchoolManagementApp.ViewModel;

namespace SchoolManagementApp.Model
{
    // Class này ánh xạ với bảng Roles trong SQL Server
    public class RoleModel : BaseViewModel
    {
        [Key]
        public int Id { get; set; }

        public string RoleName { get; set; }

        // Nếu trong SQL của bạn KHÔNG có cột Description thì hãy XÓA dòng này đi
        // public string Description { get; set; } 

        // --- CÁC QUYỀN HẠN (Dùng bool? để an toàn tuyệt đối) ---
        // Dù Database có NULL thì code cũng không bị Crash

        private bool? _canManageAccounts;
        public bool? CanManageAccounts { get => _canManageAccounts; set { _canManageAccounts = value; OnPropertyChanged(); } }

        private bool? _canManageLectureHalls;
        public bool? CanManageLectureHalls { get => _canManageLectureHalls; set { _canManageLectureHalls = value; OnPropertyChanged(); } }

        private bool? _canApproveRequests;
        public bool? CanApproveRequests { get => _canApproveRequests; set { _canApproveRequests = value; OnPropertyChanged(); } }

        private bool? _canConfigSystem;
        public bool? CanConfigSystem { get => _canConfigSystem; set { _canConfigSystem = value; OnPropertyChanged(); } }
    }
}