using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApp.Model;

public partial class EquipmentReport
{
    [Key]
    public int ReportId { get; set; }

    public int? DeviceId { get; set; }

    public int? ReportedByUserId { get; set; }

    public DateTime ReportDate { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    [ForeignKey("DeviceId")]
    [InverseProperty("EquipmentReports")]
    public virtual Device? Device { get; set; }

    [ForeignKey("ReportedByUserId")]
    [InverseProperty("EquipmentReports")]
    public virtual User? ReportedByUser { get; set; }
}
