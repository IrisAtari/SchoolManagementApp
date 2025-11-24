using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApp.Model;

[Index("DeviceCode", Name = "IX_Devices_DeviceCode")]
[Index("Status", Name = "IX_Devices_Status")]
[Index("DeviceCode", Name = "UQ__Devices__AFFB3E955A9F70E2", IsUnique = true)]
public partial class Device
{
    [Key]
    public int DeviceId { get; set; }

    [StringLength(50)]
    public string DeviceCode { get; set; } = null!;

    [StringLength(200)]
    public string Name { get; set; } = null!;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Type { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }

    public int? LectureHallId { get; set; }

    public DateTime CreatedAt { get; set; }

    [InverseProperty("Device")]
    public virtual ICollection<EquipmentReport> EquipmentReports { get; set; } = new List<EquipmentReport>();

    [ForeignKey("LectureHallId")]
    [InverseProperty("Devices")]
    public virtual LectureHall? LectureHall { get; set; }
}
