

using LeaveManagementSystem.Entities;
using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.Data.Repositories;

public interface ILeaveRequestRepository
{
    Task<IEnumerable<LeaveRequest>> GetAllAsync();
    Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId);
    Task<IEnumerable<LeaveRequest>> GetByStatusAsync(LeaveStatus status);
    Task<LeaveRequest?> GetByIdAsync(int id);
    Task<LeaveRequest> CreateAsync(LeaveRequest leaveRequest);
    Task UpdateAsync(LeaveRequest leaveRequest);
    Task DeleteAsync(int id);
    Task<int> SaveChangesAsync();
}