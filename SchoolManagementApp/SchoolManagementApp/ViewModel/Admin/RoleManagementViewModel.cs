using SchoolManagementApp.Model;
using SchoolManagementApp.Data;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SchoolManagementApp.ViewModel
{
    public class RoleManagementViewModel : BaseViewModel
    {
        // Danh sách Vai trò
        public ObservableCollection<RoleModel> RoleList { get; set; } = new ObservableCollection<RoleModel>();

        public ICommand SaveCommand { get; set; }
        public ICommand RefreshCommand { get; set; }

        public RoleManagementViewModel()
        {
            LoadData();

            // Lệnh Lưu: Lưu toàn bộ thay đổi xuống DB
            SaveCommand = new RelayCommand<object>((p) =>
            {
                try
                {
                    using (var context = new SchoolDbContext())
                    {
                        foreach (var role in RoleList)
                        {
                            var dbRole = context.Roles.FirstOrDefault(r => r.Id == role.Id);
                            if (dbRole != null)
                            {
                                // Cập nhật các quyền
                                dbRole.CanManageAccounts = role.CanManageAccounts;
                                dbRole.CanManageLectureHalls = role.CanManageLectureHalls;
                                dbRole.CanApproveRequests = role.CanApproveRequests;
                                dbRole.CanConfigSystem = role.CanConfigSystem;
                            }
                        }
                        context.SaveChanges();
                        MessageBox.Show("Đã cập nhật phân quyền thành công!");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi lưu: " + ex.Message); }
            });

            RefreshCommand = new RelayCommand<object>((p) => LoadData());
        }

        private void LoadData()
        {
            try
            {
                using (var context = new SchoolDbContext())
                {
                    var roles = context.Roles.ToList();
                    RoleList.Clear();
                    foreach (var r in roles) RoleList.Add(r);
                }
            }
            catch { }
        }
    }
}