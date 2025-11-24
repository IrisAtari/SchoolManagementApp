using System;
using SchoolManagementApp.ViewModel;

namespace SchoolManagementApp.Model
{
    public class BackupModel : BaseViewModel
    {
        private string _fileName;
        public string FileName { get => _fileName; set { _fileName = value; OnPropertyChanged(); } }

        private string _filePath; // Đường dẫn đầy đủ
        public string FilePath { get => _filePath; set { _filePath = value; OnPropertyChanged(); } }

        private DateTime _createdDate;
        public DateTime CreatedDate { get => _createdDate; set { _createdDate = value; OnPropertyChanged(); } }

        private string _size; // Dung lượng file (KB/MB)
        public string Size { get => _size; set { _size = value; OnPropertyChanged(); } }

        // Dữ liệu thực tế (Dạng JSON string) để lưu trữ nội dung
        // Trong thực tế sẽ không lưu vào Model hiển thị, nhưng ở đây ta giả lập
        public string DataContent { get; set; }
    }
}