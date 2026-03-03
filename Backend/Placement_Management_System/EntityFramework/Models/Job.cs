using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

public partial class Job
{
    [Key]
    public int JobId { get; set; }

    public int CompanyId { get; set; }

    [StringLength(100)]
    public string JobTitle { get; set; } = null!;

    public string? Description { get; set; }

    [Column("MinCGPA", TypeName = "decimal(3, 2)")]
    public decimal? MinCgpa { get; set; }

    public int? MaxBacklogs { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? SalaryPackage { get; set; }

    [StringLength(100)]
    public string? JobLocation { get; set; }

    public DateOnly LastDateToApply { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("Job")]
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Jobs")]
    public virtual Company Company { get; set; } = null!;
}
