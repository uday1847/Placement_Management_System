using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

public partial class PlacementDrife
{
    [Key]
    public int DriveId { get; set; }

    public int CompanyId { get; set; }

    public DateOnly DriveDate { get; set; }

    [StringLength(150)]
    public string? Venue { get; set; }

    public string? Description { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PlacementDrives")]
    public virtual Company Company { get; set; } = null!;
}
