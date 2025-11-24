using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Model;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace SchoolManagementApp.Data
{
    public class SchoolDbContext : DbContext
    {
        private const string ConnectionString = "Server=.\\SQLEXPRESS;Database=SchoolManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public DbSet<RoleModel> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<LectureHall> LectureHalls { get; set; }
        public DbSet<DeviceModel> Devices { get; set; }
        public DbSet<ScheduleModel> Schedules { get; set; }
        public DbSet<ExamModel> Exams { get; set; }
        public DbSet<RequestModel> Requests { get; set; }
        public DbSet<NotificationModel> Notifications { get; set; }
        // (Trong OnModelCreating không cần map gì thêm vì tên bảng trùng tên class rồi)

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        public static void TestConnection()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    context.Database.OpenConnection();
                    // MessageBox.Show("Kết nối thành công!", "Thông báo");
                    context.Database.CloseConnection();
                }
            }
            catch (System.Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message); }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- 1. USER (Đã cập nhật cho phép Null Email/Avatar) ---
            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("Users");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("UserId");

                // Các cột bắt buộc
                e.Property(x => x.DisplayName).HasColumnName("DisplayName").IsRequired();
                e.Property(x => x.Username).HasColumnName("Username").IsRequired();
                e.Property(x => x.PasswordHash).HasColumnName("PasswordHash").IsRequired();
                e.Property(x => x.Email).HasColumnName("Email").IsRequired(false);
                e.Property(x => x.AvatarPath).HasColumnName("AvatarPath").IsRequired(false);
                e.Property(x => x.RoleId).HasColumnName("RoleId").IsRequired(true);
                e.Property(x => x.Status).HasColumnName("Status").IsRequired(true);
            });

            // --- 2. ROLES ---
            modelBuilder.Entity<RoleModel>(e =>
            {
                e.ToTable("Roles"); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("RoleId");
                e.Property(x => x.CanManageAccounts).HasColumnName("CanManageAccounts").IsRequired(false);
                e.Property(x => x.CanManageLectureHalls).HasColumnName("CanManageLectureHalls").IsRequired(false);
                e.Property(x => x.CanApproveRequests).HasColumnName("CanApproveRequests").IsRequired(false);
                e.Property(x => x.CanConfigSystem).HasColumnName("CanConfigSystem").IsRequired(false);
                e.Ignore(x => x.HasErrors); e.Ignore(x => x.IsBusy);
            });

            // --- 3. LectureHalls ---
            modelBuilder.Entity<LectureHall>(e =>
            {
                // Map đúng tên bảng trong SQL Server
                e.ToTable("LECTURE_HALL");

                // Dùng Id làm khóa chính (khuyên dùng)
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id"); // Nếu trong SQL cột là Id

                // Map các cột còn lại đúng tên trong SQL
                e.Property(x => x.Code).HasColumnName("Code").IsRequired();
                e.Property(x => x.Name).HasColumnName("Name").IsRequired();
                e.Property(x => x.Capacity).HasColumnName("Capacity");
                e.Property(x => x.Status).HasColumnName("Status");

                // Bổ sung cột Location mới thêm
                e.Property(x => x.Location).HasColumnName("Location").IsRequired(false);

                e.Property(x => x.Description).HasColumnName("Description").IsRequired(false);
            });
            // ... Các cấu hình cũ ...

            // --- 7. Devices (Quản lý Thiết bị) ---
            modelBuilder.Entity<DeviceModel>(e =>
            {
                e.ToTable("Devices"); // Tên bảng trong SQL
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("Id");

                e.Property(x => x.Name).HasColumnName("Name").IsRequired();
                e.Property(x => x.Type).HasColumnName("Type");
                e.Property(x => x.Status).HasColumnName("Status");
                e.Property(x => x.Location).HasColumnName("Location");
                e.Ignore(x => x.HasErrors);
                e.Ignore(x => x.IsBusy);
            });
            // --- 4. Schedules ---
            // TRONG SchoolDbContext.cs (Phần ScheduleModel)

            // ... (Các phần trên giữ nguyên)

            // --- 4. Schedules ---
            modelBuilder.Entity<ScheduleModel>(e => {
                e.ToTable("Schedules");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("ScheduleId");

                // MAPPING CỘT (Vẫn giữ các dòng này để map dữ liệu)
                e.Property(x => x.RoomId).HasColumnName("HallId");
                e.Property(x => x.TeacherId).HasColumnName("TeacherId");
                e.Property(x => x.ClassName).HasColumnName("ClassName");
                e.Property(x => x.Subject).HasColumnName("SubjectName");

               

                e.Ignore(x => x.TeacherName);
                e.Ignore(x => x.RoomName);
            });

           
            // --- 5. Exams ---
            modelBuilder.Entity<ExamModel>(e => {
                e.ToTable("Exams");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("ExamId");

                // Mapping cột
                e.Property(x => x.ClassName).HasColumnName("ClassName");
                e.Property(x => x.RoomId).HasColumnName("HallId"); // Đảm bảo cột SQL tên là HallId
                e.Property(x => x.Subject).HasColumnName("SubjectName");

                e.Ignore(x => x.SupervisorName);
                e.Ignore(x => x.HasErrors);
                e.Ignore(x => x.IsBusy);
            });

            // --- 6. Requests ---
            
            modelBuilder.Entity<RequestModel>(e => {
                e.ToTable("Requests"); // Tên bảng
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("RequestId"); // Khớp với cột 1 trong ảnh

                // 🔥 Cập nhật đúng tên cột như trong ảnh bạn gửi
                e.Property(x => x.RequesterId).HasColumnName("RequesterId");
                e.Property(x => x.RoomId).HasColumnName("RoomId");

                e.Ignore(x => x.RequesterName);
            });
        }
    }
}