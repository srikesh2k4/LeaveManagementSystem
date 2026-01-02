
using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.DTOs;


public class ApprovalDto
{
    public int Id { get; set; }
    public int LeaveId { get; set; }
    public int LevelId { get; set; }
    public string LevelName { get; set; } = string.Empty;
    public int ApproverId { get; set; }
    public ApprovalStatus Status { get; set; }
    public string? Comments { get; set; }
    public DateTime? ApprovalDate { get; set; }
}