

using System.ComponentModel.DataAnnotations;
using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.DTOs;

public class CreateLeaveRequestDto
{
    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public LeaveType LeaveType { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }
}