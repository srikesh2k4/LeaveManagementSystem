

using AutoMapper;
using FluentAssertions;
using LeaveManagementSystem.Data.Repositories;
using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Entities;
using LeaveManagementSystem.Enums;
using LeaveManagementSystem.Exceptions;
using LeaveManagementSystem.Mappings;
using LeaveManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace LeaveManagementSystem.LeaveManagementSystem.Tests.Services;

public class LeaveRequestServiceTests
{
    private readonly Mock<ILeaveRequestRepository> _mockLeaveRepo;
    private readonly Mock<IApprovalRepository> _mockApprovalRepo;
    private readonly IMapper _mapper;
    private readonly ILeaveRequestService _service;

    public LeaveRequestServiceTests()
    {
        _mockLeaveRepo = new Mock<ILeaveRequestRepository>();
        _mockApprovalRepo = new Mock<IApprovalRepository>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), null); // Pass null for ILoggerFactory in tests
        _mapper = config.CreateMapper();

        _service = new LeaveRequestService(_mockLeaveRepo.Object, _mockApprovalRepo.Object, _mapper);
    }

    // Create Tests
    [Fact]
    public async Task CreateLeaveRequestAsync_ValidDto_ReturnsDto()
    {
        // Arrange
        var dto = new CreateLeaveRequestDto { EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2) };
        var entity = _mapper.Map<LeaveRequest>(dto);
        entity.LeaveId = 1;
        entity.Status = LeaveStatus.Pending;

        _mockLeaveRepo.Setup(r => r.CreateAsync(It.IsAny<LeaveRequest>())).ReturnsAsync(entity);
        _mockApprovalRepo.SetupSequence(r => r.CreateAsync(It.IsAny<Approval>()))
            .ReturnsAsync(new Approval { Id = 1 })
            .ReturnsAsync(new Approval { Id = 2 })
            .ReturnsAsync(new Approval { Id = 3 });

        // Act
        var result = await _service.CreateLeaveRequestAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.LeaveId.Should().Be(1);
        result.Status.Should().Be(LeaveStatus.Pending);
        result.ApprovalHistory.Should().HaveCount(3);
    }

    [Fact]
    public async Task CreateLeaveRequestAsync_StartDateAfterEndDate_ThrowsException()
    {
        // Arrange
        var dto = new CreateLeaveRequestDto { EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(2), EndDate = DateTime.UtcNow.AddDays(1) };

        // Act & Assert
        var act = () => _service.CreateLeaveRequestAsync(dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("StartDate must be before EndDate.*");
    }

    [Fact]
    public async Task CreateLeaveRequestAsync_DurationExceeds10Days_ThrowsException()
    {
        // Arrange
        var dto = new CreateLeaveRequestDto { EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(12) };

        // Act & Assert
        var act = () => _service.CreateLeaveRequestAsync(dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Leave duration must not exceed 10 days.*");
    }

    // Read Tests
    [Fact]
    public async Task GetAllLeaveRequestsAsync_ReturnsAll()
    {
        // Arrange
        var entities = new List<LeaveRequest> { new() { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow.AddDays(1), Status = LeaveStatus.Pending } };
        _mockLeaveRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval>());

        // Act
        var result = await _service.GetAllLeaveRequestsAsync();

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetLeaveRequestsByEmployeeAsync_ValidId_ReturnsFiltered()
    {
        // Arrange
        var entities = new List<LeaveRequest> { new() { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow.AddDays(1), Status = LeaveStatus.Pending } };
        _mockLeaveRepo.Setup(r => r.GetByEmployeeIdAsync(1)).ReturnsAsync(entities);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval>());

        // Act
        var result = await _service.GetLeaveRequestsByEmployeeAsync(1);

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetLeaveRequestsByStatusAsync_ValidStatus_ReturnsFiltered()
    {
        // Arrange
        var entities = new List<LeaveRequest> { new() { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow.AddDays(1), Status = LeaveStatus.Pending } };
        _mockLeaveRepo.Setup(r => r.GetByStatusAsync(LeaveStatus.Pending)).ReturnsAsync(entities);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval>());

        // Act
        var result = await _service.GetLeaveRequestsByStatusAsync(LeaveStatus.Pending);

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAllLeaveRequestsAsync_EmptyList_ReturnsEmpty()
    {
        // Arrange
        _mockLeaveRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<LeaveRequest>());

        // Act
        var result = await _service.GetAllLeaveRequestsAsync();

        // Assert
        result.Should().BeEmpty();
    }

    // Update Tests
    [Fact]
    public async Task UpdateLeaveRequestAsync_PendingStatus_UpdatesSuccessfully()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2), Status = LeaveStatus.Pending };
        var dto = new UpdateLeaveRequestDto { LeaveType = LeaveType.Casual, StartDate = DateTime.UtcNow.AddDays(3) };
        var currentApproval = new Approval { Status = ApprovalStatus.Pending };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);
        _mockLeaveRepo.Setup(r => r.UpdateAsync(It.IsAny<LeaveRequest>())).Returns(Task.CompletedTask);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval>());

        // Act
        var result = await _service.UpdateLeaveRequestAsync(1, dto);

        // Assert
        result.LeaveType.Should().Be(LeaveType.Casual);
        result.StartDate.Should().Be(DateTime.UtcNow.AddDays(3));
    }

    [Fact]
    public async Task UpdateLeaveRequestAsync_ApprovedStatus_ThrowsException()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2), Status = LeaveStatus.Approved };
        var dto = new UpdateLeaveRequestDto { LeaveType = LeaveType.Casual };
        var currentApproval = new Approval { Status = ApprovalStatus.Approved };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);

        // Act & Assert
        var act = () => _service.UpdateLeaveRequestAsync(1, dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Cannot update once approval workflow has started.*");
    }

    [Fact]
    public async Task UpdateLeaveRequestAsync_InvalidDurationAfterUpdate_ThrowsException()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2), Status = LeaveStatus.Pending };
        var dto = new UpdateLeaveRequestDto { EndDate = DateTime.UtcNow.AddDays(12) };
        var currentApproval = new Approval { Status = ApprovalStatus.Pending };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);

        // Act & Assert
        var act = () => _service.UpdateLeaveRequestAsync(1, dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Leave duration must not exceed 10 days after update.*");
    }

    [Fact]
    public async Task UpdateLeaveRequestAsync_NotFound_ThrowsException()
    {
        // Arrange
        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((LeaveRequest?)null);
        var dto = new UpdateLeaveRequestDto();

        // Act & Assert
        var act = () => _service.UpdateLeaveRequestAsync(1, dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Leave request not found.*");
    }

    [Fact]
    public async Task UpdateLeaveRequestAsync_WorkflowStarted_ThrowsException()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, Status = LeaveStatus.Pending };
        var current = new Approval { Status = ApprovalStatus.Approved }; // Started
        var dto = new UpdateLeaveRequestDto();

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(current);

        // Act & Assert
        var act = () => _service.UpdateLeaveRequestAsync(1, dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Cannot update once approval workflow has started.*");
    }

    // Delete Tests
    [Fact]
    public async Task DeleteLeaveRequestAsync_PendingAndBeforeStartDate_DeletesSuccessfully()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2), Status = LeaveStatus.Pending };
        var currentApproval = new Approval { Status = ApprovalStatus.Pending };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);
        _mockLeaveRepo.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

        // Act
        var act = () => _service.DeleteLeaveRequestAsync(1);
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task DeleteLeaveRequestAsync_ApprovedStatus_ThrowsException()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2), Status = LeaveStatus.Approved };
        var currentApproval = new Approval { Status = ApprovalStatus.Approved };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);

        // Act & Assert
        var act = () => _service.DeleteLeaveRequestAsync(1);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Cannot cancel once approval workflow has started.*");
    }

    [Fact]
    public async Task DeleteLeaveRequestAsync_OnOrAfterStartDate_ThrowsException()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(-1), EndDate = DateTime.UtcNow, Status = LeaveStatus.Pending };
        var currentApproval = new Approval { Status = ApprovalStatus.Pending };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);

        // Act & Assert
        var act = () => _service.DeleteLeaveRequestAsync(1);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Leave can only be cancelled before the start date.*");
    }

    [Fact]
    public async Task DeleteLeaveRequestAsync_NotFound_ThrowsException()
    {
        // Arrange
        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((LeaveRequest?)null);

        // Act & Assert
        var act = () => _service.DeleteLeaveRequestAsync(1);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Leave request not found.*");
    }

    [Fact]
    public async Task DeleteLeaveRequestAsync_WorkflowStarted_ThrowsException()
    {
        // Arrange
        var entity = new LeaveRequest { LeaveId = 1, Status = LeaveStatus.Pending };
        var current = new Approval { Status = ApprovalStatus.Approved };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(current);

        // Act & Assert
        var act = () => _service.DeleteLeaveRequestAsync(1);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("Cannot cancel once approval workflow has started.*");
    }

    // Multi-Level Create Test
    [Fact]
    public async Task CreateLeaveRequestAsync_ValidDto_CreatesWithPendingApprovals()
    {
        // Arrange
        var dto = new CreateLeaveRequestDto { EmployeeId = 1, LeaveType = LeaveType.Sick, StartDate = DateTime.UtcNow.AddDays(1), EndDate = DateTime.UtcNow.AddDays(2) };
        var entity = _mapper.Map<LeaveRequest>(dto);
        entity.LeaveId = 1;
        entity.Status = LeaveStatus.Pending;

        _mockLeaveRepo.Setup(r => r.CreateAsync(It.IsAny<LeaveRequest>())).ReturnsAsync(entity);
        _mockApprovalRepo.SetupSequence(r => r.CreateAsync(It.IsAny<Approval>()))
            .ReturnsAsync(new Approval { Id = 1, Status = ApprovalStatus.Pending })
            .ReturnsAsync(new Approval { Id = 2, Status = ApprovalStatus.Pending })
            .ReturnsAsync(new Approval { Id = 3, Status = ApprovalStatus.Pending });

        // Act
        var result = await _service.CreateLeaveRequestAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.ApprovalHistory.Should().HaveCount(3);
        result.ApprovalHistory.All(a => a.Status == ApprovalStatus.Pending).Should().BeTrue();
    }

    // Approve Tests
    [Fact]
    public async Task ApproveAtCurrentLevelAsync_FirstLevel_AdvancesToNext()
    {
        // Arrange
        var leave = new LeaveRequest { LeaveId = 1, Status = LeaveStatus.Pending };
        var currentApproval = new Approval { Id = 1, LeaveId = 1, LevelId = 1, Level = new ApprovalLevel { Order = 1, Name = "Manager" }, Status = ApprovalStatus.Pending };
        var dto = new ApproveLeaveRequestDto { Comments = "Level 1 OK" };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(leave);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);
        _mockApprovalRepo.Setup(r => r.UpdateAsync(It.IsAny<Approval>())).Returns(Task.CompletedTask);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval> { currentApproval });

        // Act
        var result = await _service.ApproveAtCurrentLevelAsync(1, dto);

        // Assert
        currentApproval.Status.Should().Be(ApprovalStatus.Approved);
        currentApproval.ApprovalDate.Should().NotBeNull();
        currentApproval.ApprovalDate.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        leave.Status.Should().Be(LeaveStatus.Pending); // Still pending until last
        result.ApprovalHistory.First(a => a.LevelId == 1).Status.Should().Be(ApprovalStatus.Approved);
        result.ApprovalHistory.First(a => a.LevelId == 1).Comments.Should().Be("Level 1 OK");
    }

    [Fact]
    public async Task ApproveAtCurrentLevelAsync_LastLevel_FinalizesLeave()
    {
        // Arrange
        var leave = new LeaveRequest { LeaveId = 1, Status = LeaveStatus.Pending };
        var currentApproval = new Approval { Id = 3, LeaveId = 1, LevelId = 3, Level = new ApprovalLevel { Order = 3, Name = "Director" }, Status = ApprovalStatus.Pending };
        var dto = new ApproveLeaveRequestDto();

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(leave);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);
        _mockApprovalRepo.Setup(r => r.UpdateAsync(It.IsAny<Approval>())).Returns(Task.CompletedTask);
        _mockLeaveRepo.Setup(r => r.UpdateAsync(It.IsAny<LeaveRequest>())).Returns(Task.CompletedTask);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval> { currentApproval });

        // Act
        var result = await _service.ApproveAtCurrentLevelAsync(1, dto);

        // Assert
        leave.Status.Should().Be(LeaveStatus.Approved);
        leave.ApprovalDate.Should().NotBeNull();
        leave.ApprovalDate.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        result.Status.Should().Be(LeaveStatus.Approved);
    }

    [Fact]
    public async Task ApproveAtCurrentLevelAsync_NoCurrent_ThrowsException()
    {
        // Arrange
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync((Approval?)null);
        var dto = new ApproveLeaveRequestDto();

        // Act & Assert
        var act = () => _service.ApproveAtCurrentLevelAsync(1, dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("No pending approval level found.*");
    }

    // Reject Tests
    [Fact]
    public async Task RejectAtCurrentLevelAsync_AnyLevel_RejectsAndFinalizes()
    {
        // Arrange
        var leave = new LeaveRequest { LeaveId = 1, Status = LeaveStatus.Pending };
        var currentApproval = new Approval { Id = 2, LeaveId = 1, LevelId = 2, Level = new ApprovalLevel { Order = 2, Name = "HR" }, Status = ApprovalStatus.Pending };
        var dto = new RejectLeaveRequestDto { Comments = "Rejected at HR" };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(leave);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);
        _mockApprovalRepo.Setup(r => r.UpdateAsync(It.IsAny<Approval>())).Returns(Task.CompletedTask);
        _mockLeaveRepo.Setup(r => r.UpdateAsync(It.IsAny<LeaveRequest>())).Returns(Task.CompletedTask);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval> { currentApproval });

        // Act
        var result = await _service.RejectAtCurrentLevelAsync(1, dto);

        // Assert
        currentApproval.Status.Should().Be(ApprovalStatus.Rejected);
        currentApproval.ApprovalDate.Should().NotBeNull();
        leave.Status.Should().Be(LeaveStatus.Rejected);
        result.Status.Should().Be(LeaveStatus.Rejected);
        result.ApprovalHistory.First(a => a.LevelId == 2).Comments.Should().Be("Rejected at HR");
    }

    [Fact]
    public async Task RejectAtCurrentLevelAsync_NullComments_SetsDefault()
    {
        // Arrange
        var leave = new LeaveRequest { LeaveId = 1, Status = LeaveStatus.Pending };
        var currentApproval = new Approval { Id = 1, LeaveId = 1, LevelId = 1, Status = ApprovalStatus.Pending };
        var dto = new RejectLeaveRequestDto { Comments = null };

        _mockLeaveRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(leave);
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync(currentApproval);
        _mockApprovalRepo.Setup(r => r.UpdateAsync(It.IsAny<Approval>())).Returns(Task.CompletedTask);
        _mockLeaveRepo.Setup(r => r.UpdateAsync(It.IsAny<LeaveRequest>())).Returns(Task.CompletedTask);
        _mockApprovalRepo.Setup(r => r.GetApprovalsByLeaveIdAsync(1)).ReturnsAsync(new List<Approval> { currentApproval });

        // Act
        var result = await _service.RejectAtCurrentLevelAsync(1, dto);

        // Assert
        currentApproval.Comments.Should().Be("No reason provided.");
        result.Status.Should().Be(LeaveStatus.Rejected);
    }

    [Fact]
    public async Task RejectAtCurrentLevelAsync_NoCurrent_ThrowsException()
    {
        // Arrange
        _mockApprovalRepo.Setup(r => r.GetCurrentApprovalAsync(1)).ReturnsAsync((Approval?)null);
        var dto = new RejectLeaveRequestDto();

        // Act & Assert
        var act = () => _service.RejectAtCurrentLevelAsync(1, dto);
        await act.Should().ThrowAsync<LeaveManagementException>().WithMessage("No pending approval level found.*");
    }
}




