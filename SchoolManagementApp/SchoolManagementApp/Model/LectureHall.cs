using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SchoolManagementApp.Model
{
    public class LectureHall : INotifyPropertyChanged
    {
        private int _id;
        private string _code;
        private string _name;
        private int? _capacity;
        private string _status;

        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }

        public string Code { get => _code; set { _code = value; OnPropertyChanged(); } }

        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }

        public int? Capacity { get => _capacity; set { _capacity =value; OnPropertyChanged(); } }

        // Trạng thái: Trống, Đang sử dụng, Bảo trì...
        public string? Status { get => _status; set { _status = value; OnPropertyChanged(); } }
        private string? _location;
        public string? Location { get => _location; set { _location = value; OnPropertyChanged(); } }
        private string? _description;
        public string? Description { get => _description; set { _description = value; OnPropertyChanged(); } }

        // Boilerplate code cho MVVM
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}