

using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Enums;

namespace LeaveManagementSystem.Services;

public interface ILeaveRequestService
{
    Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestDto dto);
    Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequestsAsync();
    Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeAsync(int employeeId);
    Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByStatusAsync(LeaveStatus status);
    Task<LeaveRequestDto> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto dto);
    Task DeleteLeaveRequestAsync(int id);
    Task<LeaveRequestDto> ApproveAtCurrentLevelAsync(int id, ApproveLeaveRequestDto dto);
    Task<LeaveRequestDto> RejectAtCurrentLevelAsync(int id, RejectLeaveRequestDto dto);
}