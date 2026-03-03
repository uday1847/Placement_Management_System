using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

[Index("EnrollmentNo", Name = "UQ__Students__7F686F612F2C8393", IsUnique = true)]
public partial class Student
{
    [Key]
    public int StudentId { get; set; }

    public int UserId { get; set; }

    [StringLength(20)]
    public string EnrollmentNo { get; set; } = null!;

    [StringLength(50)]
    public string Department { get; set; } = null!;

    [Column("CGPA", TypeName = "decimal(3, 2)")]
    public decimal? Cgpa { get; set; }

    public int? Backlogs { get; set; }

    [StringLength(15)]
    public string? Phone { get; set; }

    [StringLength(255)]
    public string? ResumeUrl { get; set; }

    public int? GraduationYear { get; set; }

    [InverseProperty("Student")]
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    [ForeignKey("UserId")]
    [InverseProperty("Students")]
    public virtual User? User { get; set; } = null!;
}
