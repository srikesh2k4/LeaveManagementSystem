

using LeaveManagementSystem.Data;
using LeaveManagementSystem.Entities;
using LeaveManagementSystem.Enums;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Data.Repositories;

public class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly ApplicationDbContext _context;

    public LeaveRequestRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LeaveRequest>> GetAllAsync()
    {
        return await _context.LeaveRequests
            .Include(lr => lr.Approvals)
                .ThenInclude(a => a.Level)
            .ToListAsync();
    }

    public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId)
    {
        return await _context.LeaveRequests
            .Include(lr => lr.Approvals)
                .ThenInclude(a => a.Level)
            .Where(lr => lr.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<IEnumerable<LeaveRequest>> GetByStatusAsync(LeaveStatus status)
    {
        return await _context.LeaveRequests
            .Include(lr => lr.Approvals)
                .ThenInclude(a => a.Level)
            .Where(lr => lr.Status == status)
            .ToListAsync();
    }

    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Include(lr => lr.Approvals)
                .ThenInclude(a => a.Level)
            .FirstOrDefaultAsync(lr => lr.LeaveId == id);
    }

    public async Task<LeaveRequest> CreateAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync();
        return leaveRequest;
    }

    public async Task UpdateAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Update(leaveRequest);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var leave = await GetByIdAsync(id);
        if (leave != null)
        {
            _context.LeaveRequests.Remove(leave);
            await _context.SaveChangesAsync();
        }
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}