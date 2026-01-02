

using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.DTOs;

public class UpdateLeaveRequestDto
{
    public LeaveType? LeaveType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}