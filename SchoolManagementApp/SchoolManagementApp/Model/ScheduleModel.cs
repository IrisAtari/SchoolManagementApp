using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagementApp.Model
{
    public class ScheduleModel
    {
        [Key]
        public int Id { get; set; }

        public string Subject { get; set; }

        [NotMapped]
        public string ClassId { get; set; }

        public string? ClassName { get; set; }

        public DateTime? Date { get; set; }

        public TimeSpan? StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        // ---------------------------------------------------------
        // 🔥 SỬA LỖI QUAN TRỌNG TẠI ĐÂY 🔥
        // Đổi RoomId từ int? sang string? để khớp với dữ liệu trong SQL
        // Nếu để int, nó sẽ crash khi gặp dữ liệu chuỗi (ví dụ "PH01")
        // ---------------------------------------------------------
        public string? RoomId { get; set; }

        // Tạm thời bỏ ForeignKey để tránh lỗi binding nếu kiểu dữ liệu chưa khớp hoàn toàn
        // [ForeignKey("RoomId")]
        //[NotMapped] // Thêm NotMapped để EF không cố gắng map quan hệ này tự động gây lỗi
        //public virtual LectureHall? Room { get; set; }


        // ---------------------------------------------------------
        // Kiểm tra cả TeacherId. Thường thì Id giáo viên là số (int), 
        // nhưng nếu SQL lưu là "GV001" thì bạn cũng cần đổi dòng dưới thành string?
        // Ở đây tôi tạm giữ là int?, nếu vẫn lỗi thì bạn đổi thành string? nhé.
        // ---------------------------------------------------------
        public int? TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public virtual User? Teacher { get; set; }

        public string? Status { get; set; }

        [NotMapped]
        public string TeacherName { get; set; }

        [NotMapped]
        public string RoomName { get; set; }
    }
}