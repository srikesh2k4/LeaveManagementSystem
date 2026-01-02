

using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Enums;
using LeaveManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
namespace LeaveManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRequestService _service;

    public LeaveRequestsController(ILeaveRequestService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> Create([FromBody] CreateLeaveRequestDto dto)
    {
        var result = await _service.CreateLeaveRequestAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.LeaveId }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetAll()
    {
        var result = await _service.GetAllLeaveRequestsAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LeaveRequestDto>> GetById(int id)
    {
        try
        {
            var all = await _service.GetAllLeaveRequestsAsync();
            var result = all.FirstOrDefault(l => l.LeaveId == id);
            if (result == null) return NotFound("Leave request not found.");
            return Ok(result);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetByEmployee(int employeeId)
    {
        var result = await _service.GetLeaveRequestsByEmployeeAsync(employeeId);
        return Ok(result);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetByStatus(LeaveStatus status)
    {
        var result = await _service.GetLeaveRequestsByStatusAsync(status);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LeaveRequestDto>> Update(int id, [FromBody] UpdateLeaveRequestDto dto)
    {
        var result = await _service.UpdateLeaveRequestAsync(id, dto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteLeaveRequestAsync(id);
        return NoContent();
    }

    [HttpPut("{id}/approve")]
    public async Task<ActionResult<LeaveRequestDto>> Approve(int id, [FromBody] ApproveLeaveRequestDto dto)
    {
        var result = await _service.ApproveAtCurrentLevelAsync(id, dto);
        return Ok(result);
    }

    [HttpPut("{id}/reject")]
    public async Task<ActionResult<LeaveRequestDto>> Reject(int id, [FromBody] RejectLeaveRequestDto dto)
    {
        var result = await _service.RejectAtCurrentLevelAsync(id, dto);
        return Ok(result);
    }
}