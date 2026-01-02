
using System.Linq.Expressions;
using AutoMapper;
using LeaveManagementSystem.Data.Repositories;
using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Entities;
using LeaveManagementSystem.Enums;
using LeaveManagementSystem.Exceptions;


namespace LeaveManagementSystem.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly ILeaveRequestRepository _leaveRepo;
    private readonly IApprovalRepository _approvalRepo;
    private readonly IMapper _mapper;
    private readonly int _maxLevels = 3; // Configurable

    public LeaveRequestService(ILeaveRequestRepository leaveRepo, IApprovalRepository approvalRepo, IMapper mapper)
    {
        _leaveRepo = leaveRepo;
        _approvalRepo = approvalRepo;
        _mapper = mapper;
    }

    public async Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestDto dto)
    {
        // Existing validations
        if (dto.StartDate >= dto.EndDate)
        {
            throw new LeaveManagementException("StartDate must be before EndDate.", System.Net.HttpStatusCode.BadRequest);
        }

        var duration = (dto.EndDate - dto.StartDate).Days + 1;
        if (duration > 10)
        {
            throw new LeaveManagementException("Leave duration must not exceed 10 days.", System.Net.HttpStatusCode.BadRequest);
        }

        var leaveRequest = _mapper.Map<LeaveRequest>(dto);
        leaveRequest.Status = LeaveStatus.Pending;

        var createdLeave = await _leaveRepo.CreateAsync(leaveRequest);

        // Create Pending approvals for each level (dummy ApproverId=0; real: based on hierarchy)
        for (int level = 1; level <= _maxLevels; level++)
        {
            var approval = new Approval
            {
                LeaveId = createdLeave.LeaveId,
                LevelId = level,
                ApproverId = level, // Simplified: level as approver
                Status = ApprovalStatus.Pending
            };
            await _approvalRepo.CreateAsync(approval);
        }

        await _leaveRepo.SaveChangesAsync(); // Ensure all saved
        return await GetLeaveRequestWithHistoryAsync(createdLeave.LeaveId);
    }

    // Helper to get with history
    private async Task<LeaveRequestDto> GetLeaveRequestWithHistoryAsync(int id)
    {
        var leave = await _leaveRepo.GetByIdAsync(id);
        if (leave == null) throw new LeaveManagementException("Leave request not found.", System.Net.HttpStatusCode.NotFound);

        var approvals = await _approvalRepo.GetApprovalsByLeaveIdAsync(id);
        var dto = _mapper.Map<LeaveRequestDto>(leave);
        dto.ApprovalHistory = _mapper.Map<IEnumerable<ApprovalDto>>(approvals);
        return dto;
    }

    public async Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequestsAsync()
    {
        var leaves = await _leaveRepo.GetAllAsync();
        var dtos = _mapper.Map<IEnumerable<LeaveRequestDto>>(leaves);
        foreach (var dto in dtos)
        {
            var approvals = await _approvalRepo.GetApprovalsByLeaveIdAsync(dto.LeaveId);
            ((List<ApprovalDto>)dto.ApprovalHistory).AddRange(_mapper.Map<IEnumerable<ApprovalDto>>(approvals));
        }
        return dtos;
    }

    public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeAsync(int employeeId)
    {
        var leaves = await _leaveRepo.GetByEmployeeIdAsync(employeeId);
        var dtos = _mapper.Map<IEnumerable<LeaveRequestDto>>(leaves);
        foreach (var dto in dtos)
        {
            var approvals = await _approvalRepo.GetApprovalsByLeaveIdAsync(dto.LeaveId);
            ((List<ApprovalDto>)dto.ApprovalHistory).AddRange(_mapper.Map<IEnumerable<ApprovalDto>>(approvals));
        }
        return dtos;
    }

    public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByStatusAsync(LeaveStatus status)
    {
        var leaves = await _leaveRepo.GetByStatusAsync(status);
        var dtos = _mapper.Map<IEnumerable<LeaveRequestDto>>(leaves);
        foreach (var dto in dtos)
        {
            var approvals = await _approvalRepo.GetApprovalsByLeaveIdAsync(dto.LeaveId);
            ((List<ApprovalDto>)dto.ApprovalHistory).AddRange(_mapper.Map<IEnumerable<ApprovalDto>>(approvals));
        }
        return dtos;
    }

    public async Task<LeaveRequestDto> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto dto)
    {
        var existing = await _leaveRepo.GetByIdAsync(id);
        if (existing == null)
        {
            throw new LeaveManagementException("Leave request not found.", System.Net.HttpStatusCode.NotFound);
        }

        // Only if no approvals started (all Pending at level 1)
        var currentApproval = await _approvalRepo.GetCurrentApprovalAsync(id);
        if (currentApproval != null && currentApproval.Status != ApprovalStatus.Pending)
        {
            throw new LeaveManagementException("Cannot update once approval workflow has started.", System.Net.HttpStatusCode.Forbidden);
        }

        // Existing update logic...
        if (dto.LeaveType.HasValue) existing.LeaveType = dto.LeaveType.Value;
        if (dto.StartDate.HasValue) existing.StartDate = dto.StartDate.Value;
        if (dto.EndDate.HasValue) existing.EndDate = dto.EndDate.Value;

        if (existing.StartDate >= existing.EndDate)
        {
            throw new LeaveManagementException("StartDate must be before EndDate after update.", System.Net.HttpStatusCode.BadRequest);
        }
        var duration = (existing.EndDate - existing.StartDate).Days + 1;
        if (duration > 10)
        {
            throw new LeaveManagementException("Leave duration must not exceed 10 days after update.", System.Net.HttpStatusCode.BadRequest);
        }

        await _leaveRepo.UpdateAsync(existing);
        return await GetLeaveRequestWithHistoryAsync(id);
    }

    public async Task DeleteLeaveRequestAsync(int id)
    {
        var existing = await _leaveRepo.GetByIdAsync(id);
        if (existing == null)
        {
            throw new LeaveManagementException("Leave request not found.", System.Net.HttpStatusCode.NotFound);
        }

        // Only if workflow not started
        var currentApproval = await _approvalRepo.GetCurrentApprovalAsync(id);
        if (currentApproval != null && currentApproval.Status != ApprovalStatus.Pending)
        {
            throw new LeaveManagementException("Cannot cancel once approval workflow has started.", System.Net.HttpStatusCode.Forbidden);
        }

        if (DateTime.UtcNow >= existing.StartDate)
        {
            throw new LeaveManagementException("Leave can only be cancelled before the start date.", System.Net.HttpStatusCode.Forbidden);
        }

        await _leaveRepo.DeleteAsync(id);
    }

    public async Task<LeaveRequestDto> ApproveAtCurrentLevelAsync(int id, ApproveLeaveRequestDto dto)
    {
        var current = await _approvalRepo.GetCurrentApprovalAsync(id);
        if (current == null)
        {
            throw new LeaveManagementException("No pending approval level found.", System.Net.HttpStatusCode.Forbidden);
        }

        // Assume caller is valid approver for level; in real: validate ApproverId

        current.Status = ApprovalStatus.Approved;
        current.ApprovalDate = DateTime.UtcNow;
        current.Comments = dto.Comments;

        await _approvalRepo.UpdateAsync(current);

        // If last level, finalize
        if (current.Level.Order == _maxLevels)
        {
            var leave = await _leaveRepo.GetByIdAsync(id);
            if (leave != null)
            {
                leave.Status = LeaveStatus.Approved;
                leave.ApprovalDate = DateTime.UtcNow;
                await _leaveRepo.UpdateAsync(leave);
            }
        }

        return await GetLeaveRequestWithHistoryAsync(id);
    }

    public async Task<LeaveRequestDto> RejectAtCurrentLevelAsync(int id, RejectLeaveRequestDto dto)
    {
        var current = await _approvalRepo.GetCurrentApprovalAsync(id);
        if (current == null)
        {
            throw new LeaveManagementException("No pending approval level found.", System.Net.HttpStatusCode.Forbidden);
        }

        // Reject cascades: set all subsequent to Rejected (optional; here just current and finalize)
        current.Status = ApprovalStatus.Rejected;
        current.ApprovalDate = DateTime.UtcNow;
        current.Comments = dto.Comments ?? "No reason provided.";

        await _approvalRepo.UpdateAsync(current);

        // Finalize rejection
        var leave = await _leaveRepo.GetByIdAsync(id);
        if (leave != null)
        {
            leave.Status = LeaveStatus.Rejected;
            leave.ApprovalDate = DateTime.UtcNow;
            await _leaveRepo.UpdateAsync(leave);
        }

        return await GetLeaveRequestWithHistoryAsync(id);
    }
}