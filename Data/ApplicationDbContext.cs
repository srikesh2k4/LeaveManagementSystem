

using LeaveManagementSystem.Entities;
using LeaveManagementSystem.Enums;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<ApprovalLevel> ApprovalLevels { get; set; }
    public DbSet<Approval> Approvals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // LeaveRequest
        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasKey(e => e.LeaveId);
            entity.Property(e => e.LeaveId).ValueGeneratedOnAdd();
            entity.Property(e => e.EmployeeId).IsRequired();
            entity.Property(e => e.LeaveType).IsRequired();
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasDefaultValueSql("1"); // Pending
            entity.Property(e => e.Comments);
            entity.Property(e => e.ApprovalDate);
        });

        // ApprovalLevel - Seed 3 levels
        modelBuilder.Entity<ApprovalLevel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Order).IsRequired();
        });
        modelBuilder.Entity<ApprovalLevel>().HasData(
            new ApprovalLevel { Id = 1, Name = "Manager", Order = 1 },
            new ApprovalLevel { Id = 2, Name = "HR", Order = 2 },
            new ApprovalLevel { Id = 3, Name = "Director", Order = 3 }
        );

        // Approval
        modelBuilder.Entity<Approval>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LeaveId).IsRequired();
            entity.Property(e => e.LevelId).IsRequired();
            entity.Property(e => e.ApproverId).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasDefaultValueSql("1"); // Pending
            entity.Property(e => e.Comments);
            entity.Property(e => e.ApprovalDate);
            entity.HasOne(a => a.Leave).WithMany(lr => lr.Approvals).HasForeignKey(a => a.LeaveId);
            entity.HasOne(a => a.Level).WithMany().HasForeignKey(a => a.LevelId);
        });

        base.OnModelCreating(modelBuilder);
    }
}