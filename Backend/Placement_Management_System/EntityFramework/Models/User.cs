using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

[Index("Email", Name = "UQ__Users__A9D10534027411FD", IsUnique = true)]
public partial class User
{
    [Key]
    public int UserId { get; set; }

    [StringLength(20)]
    public string? Name { get; set; }

    [StringLength(30)]
    public string Email { get; set; } = null!;

    [StringLength(32)]
    public string? PasswordHash { get; set; }

    [StringLength(12)]
    public string? Role { get; set; }

    public DateTime? CreateAt { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<Company> Companies { get; set; } = new List<Company>();

    [InverseProperty("User")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
