using LeaveManagementSystem.Data;
using LeaveManagementSystem.Entities;
using LeaveManagementSystem.Enums;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Data.Repositories;

public class ApprovalRepository : IApprovalRepository
{
    private readonly ApplicationDbContext _context;

    public ApprovalRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Approval?> GetCurrentApprovalAsync(int leaveId)
    {
        return await _context.Approvals
            .Include(a => a.Level)
            .Where(a => a.LeaveId == leaveId && a.Status == ApprovalStatus.Pending)
            .OrderBy(a => a.Level.Order)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Approval>> GetApprovalsByLeaveIdAsync(int leaveId)
    {
        return await _context.Approvals
            .Include(a => a.Level)
            .Where(a => a.LeaveId == leaveId)
            .OrderBy(a => a.Level.Order)
            .ToListAsync();
    }

    public async Task<Approval> CreateAsync(Approval approval)
    {
        _context.Approvals.Add(approval);
        await _context.SaveChangesAsync();
        return approval;
    }

    public async Task UpdateAsync(Approval approval)
    {
        _context.Approvals.Update(approval);
        await _context.SaveChangesAsync();
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}