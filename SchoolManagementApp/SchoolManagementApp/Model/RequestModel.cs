using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagementApp.Model
{
    public class RequestModel
    {
        [Key]
        public int Id { get; set; }

        public string? RequestType { get; set; }

        public string? Content { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        public string? Status { get; set; }

        // 🔥 SỬA 1: Đổi thành string? để tránh lỗi "String to Int" nếu ID là chữ
        // Lưu ý: Kiểm tra xem trong SQL bảng Requests cột này tên là "UserId" hay "RequesterId" nhé
        public int? RequesterId { get; set; }

        // 🔥 SỬA 2: Xóa/Comment đoạn quan hệ này để tránh lỗi "Not compatible"
        // [ForeignKey("RequesterId")]
        // public virtual User? Requester { get; set; }
        public string? RoomId { get; set; }
        // --- Cho phép get/set thoải mái ---
        [NotMapped]
        public string? RequesterName { get; set; }
    }
}