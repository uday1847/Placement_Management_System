using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

[Index("StudentId", "JobId", Name = "UQ_Student_Job", IsUnique = true)]
public partial class Application
{
    [Key]
    public int ApplicationId { get; set; }

    public int StudentId { get; set; }

    public int JobId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AppliedDate { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("Applications")]
    public virtual Job? Job { get; set; } = null!;

    [InverseProperty("Application")]
    public virtual ICollection<ShortlistedStudent>? ShortlistedStudents { get; set; } = new List<ShortlistedStudent>();

    [ForeignKey("StudentId")]
    [InverseProperty("Applications")]
    public virtual Student? Student { get; set; } = null!;
}
