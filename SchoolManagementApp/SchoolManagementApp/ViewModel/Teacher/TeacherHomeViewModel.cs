using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel.Teacher
{
    public class TeacherHomeViewModel : BaseViewModel
    {
        // Biến lưu user hiện tại
        private User _currentUser;

        public ObservableCollection<ScheduleModel> MySchedules { get; set; } = new ObservableCollection<ScheduleModel>();
        public ObservableCollection<ExamModel> MyExams { get; set; } = new ObservableCollection<ExamModel>();

        public ICommand RefreshCommand { get; set; }

        // Constructor nhận vào User
        public TeacherHomeViewModel(User user)
        {
            _currentUser = user;
            RefreshCommand = new RelayCommand<object>((p) => LoadTeacherData());
            LoadTeacherData();
        }

        private void LoadTeacherData()
        {
            if (_currentUser == null) return;
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var rooms = context.LectureHalls.ToList();

                    // Load Lịch Dạy
                    var schedules = context.Schedules.Where(s => s.TeacherId == _currentUser.Id).OrderByDescending(s => s.Date).ToList();
                    MySchedules.Clear();
                    foreach (var s in schedules)
                    {
                        var r = rooms.FirstOrDefault(x => x.Code == s.RoomId);
                        s.RoomName = r?.Name ?? s.RoomId;
                        MySchedules.Add(s);
                    }

                    // Load Lịch Thi
                    var exams = context.Exams.Where(e => e.SupervisorId == _currentUser.Id).OrderByDescending(e => e.Date).ToList();
                    MyExams.Clear();
                    foreach (var e in exams)
                    {
                        var r = rooms.FirstOrDefault(x => x.Code == e.RoomId);
                        e.Subject = $"{e.Subject} (Phòng: {r?.Name ?? e.RoomId})";
                        MyExams.Add(e);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}