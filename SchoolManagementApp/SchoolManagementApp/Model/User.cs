using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagementApp.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string DisplayName { get; set; } // Bắt buộc

        [Required]
        public string Username { get; set; }    // Bắt buộc

        [Required]
        public string PasswordHash { get; set; } // Bắt buộc

        // 👇 SỬA QUAN TRỌNG: Thêm dấu ? để cho phép Null (string?)
        public string? Email { get; set; }

        public string? AvatarPath { get; set; }

        // Các số cũng cho phép Null
        public int RoleId { get; set; }
        public int Status { get; set; }

        // --- Thuộc tính hiển thị ---
        [NotMapped]
        public string? Role { get; set; }
        [NotMapped]
        public string? StatusDisplay { get; set; }
        [NotMapped]
        public int DisplayIndex { get; set; }
        // Trong Model/User.cs
        [NotMapped]
        public string RoleName { get; set; } // Thuộc tính này chỉ để hiển thị lên bảng
    }
}