using System;
using System.ComponentModel.DataAnnotations.Schema; // 👈 1. NHỚ THÊM DÒNG NÀY
using SchoolManagementApp.ViewModel;

namespace SchoolManagementApp.Model
{
    public class ExamModel : BaseViewModel
    {
        private int _id;
        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }

        private DateTime _date;
        public DateTime Date { get => _date; set { _date = value; OnPropertyChanged(); } }

        private TimeSpan _startTime;
        public TimeSpan StartTime { get => _startTime; set { _startTime = value; OnPropertyChanged(); } }

        private TimeSpan _endTime;
        public TimeSpan EndTime { get => _endTime; set { _endTime = value; OnPropertyChanged(); } }

        private string _subject;
        public string Subject { get => _subject; set { _subject = value; OnPropertyChanged(); } }

        private string? _className;
        public string? ClassName { get => _className; set { _className = value; OnPropertyChanged(); } }

        // --- GIÁM THỊ ---
        private int? _supervisorId;
        public int? SupervisorId { get => _supervisorId; set { _supervisorId = value; OnPropertyChanged(); } }

        private string _supervisorName;
        public string SupervisorName { get => _supervisorName; set { _supervisorName = value; OnPropertyChanged(); } }

        // --- PHÒNG THI ---
        private string? _roomId;
        public string? RoomId // Giữ nguyên cái này để lưu MÃ (VD: A101)
        {
            get => _roomId;
            set { _roomId = value; OnPropertyChanged(); }
        }

        // 👇👇👇 2. THÊM CÁI NÀY ĐỂ HIỂN THỊ TÊN (VD: Giảng đường A1) 👇👇👇
        private string? _roomName;
        [NotMapped] // Đánh dấu để SQL không tìm cột này
        public string? RoomName
        {
            get => _roomName;
            set { _roomName = value; OnPropertyChanged(); }
        }

        private string? _status;
        public string? Status { get => _status; set { _status = value; OnPropertyChanged(); } }
    }
}