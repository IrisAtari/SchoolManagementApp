using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SchoolManagementApp.ViewModel;

namespace SchoolManagementApp.Model
{
    public class DeviceModel : BaseViewModel
    {
        private int _id;
        [Key]
        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }

        private string _name;
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }

        private string _type;
        public string Type { get => _type; set { _type = value; OnPropertyChanged(); } }

        private string _status;
        public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }

        private string _location;
        public string Location { get => _location; set { _location = value; OnPropertyChanged(); } }

        // Nếu bạn muốn liên kết thiết bị vào một phòng cụ thể (Option nâng cao)
        // public int? RoomId { get; set; } 
    }
}