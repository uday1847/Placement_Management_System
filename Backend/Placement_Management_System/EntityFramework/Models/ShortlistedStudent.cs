using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

public partial class ShortlistedStudent
{
    [Key]
    public int Id { get; set; }

    public int ApplicationId { get; set; }

    public int? RoundNumber { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [ForeignKey("ApplicationId")]
    [InverseProperty("ShortlistedStudents")]
    public virtual Application Application { get; set; } = null!;
}
