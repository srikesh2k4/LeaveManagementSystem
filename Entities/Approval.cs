using System.ComponentModel.DataAnnotations;
using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.Entities;

public class Approval
{
    public int Id { get; set; }

    [Required]
    public int LeaveId { get; set; }

    public LeaveRequest Leave { get; set; } = null!;

    [Required]
    public int LevelId { get; set; }

    public ApprovalLevel Level { get; set; } = null!;

    [Required]
    public int ApproverId { get; set; } // Simplified; in real: FK to User

    [Required]
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

    public string? Comments { get; set; }

    public DateTime? ApprovalDate { get; set; }
}
