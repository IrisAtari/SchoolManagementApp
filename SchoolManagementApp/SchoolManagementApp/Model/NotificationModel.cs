using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementApp.Model
{
    public class NotificationModel
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string TargetRole { get; set; } // All, Teacher, Student
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsSent { get; set; } = true;
    }
}