using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

[Index("Email", Name = "UQ__Companie__A9D10534F20BFAD0", IsUnique = true)]
public partial class Company
{
    [Key]
    public int CompanyId { get; set; }

    [StringLength(30)]
    public string CompanyName { get; set; } = null!;

    [StringLength(40)]
    public string? Website { get; set; }

    [StringLength(50)]
    public string? Location { get; set; }

    [Column("HRContact")]
    [StringLength(15)]
    public string? Hrcontact { get; set; }

    [StringLength(30)]
    public string Email { get; set; } = null!;

    public int CreatedBy { get; set; }

    public bool? IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("Companies")]
    public virtual User CreatedByNavigation { get; set; } = null!;

    [InverseProperty("Company")]
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

    [InverseProperty("Company")]
    public virtual ICollection<PlacementDrife> PlacementDrives { get; set; } = new List<PlacementDrife>();
}
