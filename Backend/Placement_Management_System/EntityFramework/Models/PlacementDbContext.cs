using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Models;

public partial class PlacementDbContext : DbContext
{
    public PlacementDbContext()
    {
    }

    public PlacementDbContext(DbContextOptions<PlacementDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<PlacementDrife> PlacementDrives { get; set; }

    public virtual DbSet<ShortlistedStudent> ShortlistedStudents { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<User> Users { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=RYSUNLAP5269\\MSSQLSERVER2019;Database=PlacementManagementDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.ApplicationId).HasName("PK__Applicat__C93A4C99D2DBABF6");

            entity.Property(e => e.AppliedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Applied");

            entity.HasOne(d => d.Job).WithMany(p => p.Applications).HasConstraintName("FK_Applications_Jobs");

            entity.HasOne(d => d.Student).WithMany(p => p.Applications).HasConstraintName("FK_Applications_Students");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__Companie__2D971CAC6CA826BE");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Companies)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Companies_Users");
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.JobId).HasName("PK__Jobs__056690C2B9A05587");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxBacklogs).HasDefaultValue(0);

            entity.HasOne(d => d.Company).WithMany(p => p.Jobs).HasConstraintName("FK_Jobs_Companies");
        });

        modelBuilder.Entity<PlacementDrife>(entity =>
        {
            entity.HasKey(e => e.DriveId).HasName("PK__Placemen__9610CA18B6DCD94E");

            entity.HasOne(d => d.Company).WithMany(p => p.PlacementDrives).HasConstraintName("FK_Drives_Companies");
        });

        modelBuilder.Entity<ShortlistedStudent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Shortlis__3214EC0793F61167");

            entity.Property(e => e.Status).HasDefaultValue("Pending");

            entity.HasOne(d => d.Application).WithMany(p => p.ShortlistedStudents).HasConstraintName("FK_Shortlisted_Applications");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Students__32C52B99256B9F0C");

            entity.Property(e => e.Backlogs).HasDefaultValue(0);

            entity.HasOne(d => d.User).WithMany(p => p.Students).HasConstraintName("FK_Students_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C2DECCD9E");

            entity.Property(e => e.CreateAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Role).HasDefaultValue("Student");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
