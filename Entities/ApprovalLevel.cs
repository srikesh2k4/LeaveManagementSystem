

using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Entities;

public class ApprovalLevel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty; // e.g., "Manager", "HR"

    public int Order { get; set; } // 1,2,3 for sequencing
}