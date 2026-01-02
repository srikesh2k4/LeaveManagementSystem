

using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.DTOs;

public class LeaveRequestDto
{
    public int LeaveId { get; set; }
    public int EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public LeaveStatus Status { get; set; }
    public string? Comments { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public IEnumerable<ApprovalDto> ApprovalHistory { get; set; } = Enumerable.Empty<ApprovalDto>();
}