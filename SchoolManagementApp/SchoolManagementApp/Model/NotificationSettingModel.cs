using SchoolManagementApp.ViewModel;

namespace SchoolManagementApp.Model
{
    public class NotificationSettingModel : BaseViewModel
    {
        private string _key;
        public string Key { get => _key; set { _key = value; OnPropertyChanged(); } }

        private string _displayName;
        public string DisplayName { get => _displayName; set { _displayName = value; OnPropertyChanged(); } }

        private string _description;
        public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }

        private bool _isEnabled;
        public bool IsEnabled { get => _isEnabled; set { _isEnabled = value; OnPropertyChanged(); } }

        private string _category;
        public string Category { get => _category; set { _category = value; OnPropertyChanged(); } }

        // THÊM THUỘC TÍNH NÀY (Để lưu tên Icon, ví dụ "Email", "Bell")
        private string _iconKind;
        public string IconKind { get => _iconKind; set { _iconKind = value; OnPropertyChanged(); } }
    }
}