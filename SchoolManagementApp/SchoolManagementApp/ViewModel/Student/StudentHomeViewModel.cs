using SchoolManagementApp.Data;
using SchoolManagementApp.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace SchoolManagementApp.ViewModel.Student
{
    public class StudentHomeViewModel : BaseViewModel
    {
        public ObservableCollection<ScheduleModel> ScheduleList { get; set; } = new ObservableCollection<ScheduleModel>();
        public ObservableCollection<ExamModel> ExamList { get; set; } = new ObservableCollection<ExamModel>();

        public StudentHomeViewModel()
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    // Lấy thông tin phòng để map tên
                    var rooms = context.LectureHalls.ToList();
                    var teachers = context.Users.ToList();

                    // 1. Tải Lịch Học (Tạm thời lấy hết)
                    var schedules = context.Schedules.OrderByDescending(s => s.Date).ToList();
                    ScheduleList.Clear();
                    foreach (var s in schedules)
                    {
                        var r = rooms.FirstOrDefault(x => x.Code == s.RoomId);
                        var t = teachers.FirstOrDefault(u => u.Id == s.TeacherId);

                        s.RoomName = r?.Name ?? s.RoomId; // Map tên phòng
                        s.TeacherName = t?.DisplayName ?? "Chưa rõ"; // Map tên GV

                        ScheduleList.Add(s);
                    }

                    // 2. Tải Lịch Thi
                    var exams = context.Exams.OrderByDescending(e => e.Date).ToList();
                    ExamList.Clear();
                    foreach (var e in exams) ExamList.Add(e);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }
    }
}