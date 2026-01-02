

using System.ComponentModel.DataAnnotations;
using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.Entities;

public class LeaveRequest
{
    public int LeaveId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public LeaveType LeaveType { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

    public string? Comments { get; set; } // Overall comments, if needed

    public DateTime? ApprovalDate { get; set; } // Final approval date

    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
}