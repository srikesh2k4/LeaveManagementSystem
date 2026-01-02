

using LeaveManagementSystem.Entities;
using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.Data.Repositories;

public interface IApprovalRepository
{
    Task<Approval?> GetCurrentApprovalAsync(int leaveId); // First Pending
    Task<IEnumerable<Approval>> GetApprovalsByLeaveIdAsync(int leaveId);
    Task<Approval> CreateAsync(Approval approval);
    Task UpdateAsync(Approval approval);
    Task<int> SaveChangesAsync();
}