using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimesheetHRAPI.DTOs.Request;
using TimesheetHRAPI.DTOs.Response;
using TimesheetHRAPI.Interfaces;

namespace TimesheetHRAPI.Controllers
{
    // ─── Projects Controller ───────────────────────────────────────
    [Authorize]
    public class ProjectsController : BaseController
    {
        private readonly IProjectService _projectService;
        public ProjectsController(IProjectService projectService) { _projectService = projectService; }

        /// <summary>Get all projects.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<ProjectResponseDto>>), 200)]
        public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false)
        {
            var result = await _projectService.GetAllAsync(activeOnly);
            return Ok(ApiResponseDto<IEnumerable<ProjectResponseDto>>.Ok(result));
        }

        /// <summary>Get project by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<ProjectResponseDto>), 200)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _projectService.GetByIdAsync(id);
            return Ok(ApiResponseDto<ProjectResponseDto>.Ok(result));
        }

        /// <summary>Create a project. [HR/Admin]</summary>
        [HttpPost]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<ProjectResponseDto>), 201)]
        public async Task<IActionResult> Create([FromBody] CreateProjectDto request)
        {
            var result = await _projectService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponseDto<ProjectResponseDto>.Ok(result, "Project created."));
        }

        /// <summary>Update a project. [HR/Admin]</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<ProjectResponseDto>), 200)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateProjectDto request)
        {
            var result = await _projectService.UpdateAsync(id, request);
            return Ok(ApiResponseDto<ProjectResponseDto>.Ok(result, "Project updated."));
        }

        /// <summary>Delete a project. [HR/Admin]</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _projectService.DeleteAsync(id);
            return Ok(ApiResponseDto<object>.Ok(null!, "Project deleted."));
        }
    }

    // ─── OvertimeRules Controller ──────────────────────────────────
    [Authorize]
    public class OvertimeRulesController : BaseController
    {
        private readonly IOvertimeRuleService _overtimeService;
        public OvertimeRulesController(IOvertimeRuleService overtimeService) { _overtimeService = overtimeService; }

        /// <summary>Get all overtime rules.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<OvertimeRuleResponseDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _overtimeService.GetAllAsync();
            return Ok(ApiResponseDto<IEnumerable<OvertimeRuleResponseDto>>.Ok(result));
        }

        /// <summary>Get active rule for department (null = company-wide).</summary>
        [HttpGet("active")]
        [ProducesResponseType(typeof(ApiResponseDto<OvertimeRuleResponseDto>), 200)]
        public async Task<IActionResult> GetActive([FromQuery] string? department = null)
        {
            var result = await _overtimeService.GetActiveRuleAsync(department);
            return Ok(ApiResponseDto<OvertimeRuleResponseDto?>.Ok(result));
        }

        /// <summary>Get overtime rule by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<OvertimeRuleResponseDto>), 200)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _overtimeService.GetByIdAsync(id);
            return Ok(ApiResponseDto<OvertimeRuleResponseDto>.Ok(result));
        }

        /// <summary>Calculate overtime for given hours/date. [Employee]</summary>
        [HttpGet("calculate")]
        [ProducesResponseType(typeof(ApiResponseDto<decimal>), 200)]
        public async Task<IActionResult> Calculate([FromQuery] decimal hours, [FromQuery] DateTime date,
            [FromQuery] string? department = null)
        {
            var result = await _overtimeService.CalculateOvertimeAsync(GetCurrentUserId(), hours, date, department);
            return Ok(ApiResponseDto<decimal>.Ok(result, $"Calculated {result} overtime hours."));
        }

        /// <summary>Create an overtime rule. [HR/Admin]</summary>
        [HttpPost]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<OvertimeRuleResponseDto>), 201)]
        public async Task<IActionResult> Create([FromBody] CreateOvertimeRuleDto request)
        {
            var result = await _overtimeService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponseDto<OvertimeRuleResponseDto>.Ok(result, "Overtime rule created."));
        }

        /// <summary>Update an overtime rule. [HR/Admin]</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<OvertimeRuleResponseDto>), 200)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateOvertimeRuleDto request)
        {
            var result = await _overtimeService.UpdateAsync(id, request);
            return Ok(ApiResponseDto<OvertimeRuleResponseDto>.Ok(result, "Overtime rule updated."));
        }

        /// <summary>Delete an overtime rule. [HR/Admin]</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _overtimeService.DeleteAsync(id);
            return Ok(ApiResponseDto<object>.Ok(null!, "Overtime rule deleted."));
        }
    }

    // ─── LeaveRequests Controller ──────────────────────────────────
    [Authorize]
    public class LeaveRequestsController : BaseController
    {
        private readonly ILeaveRequestService _leaveService;
        public LeaveRequestsController(ILeaveRequestService leaveService) { _leaveService = leaveService; }

        /// <summary>Get all leave requests (HR/Supervisor sees all; employee sees own).</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponseDto<PagedResponseDto<LeaveRequestResponseDto>>), 200)]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
            [FromQuery] string? status = null, [FromQuery] int? userId = null)
        {
            var result = await _leaveService.GetAllAsync(page, pageSize, status, userId, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<PagedResponseDto<LeaveRequestResponseDto>>.Ok(result));
        }

        /// <summary>Get current employee's leave requests.</summary>
        [HttpGet("my")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<LeaveRequestResponseDto>>), 200)]
        public async Task<IActionResult> GetMy()
        {
            var result = await _leaveService.GetMyRequestsAsync(GetCurrentUserId());
            return Ok(ApiResponseDto<IEnumerable<LeaveRequestResponseDto>>.Ok(result));
        }

        /// <summary>Get leave request by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<LeaveRequestResponseDto>), 200)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _leaveService.GetByIdAsync(id, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<LeaveRequestResponseDto>.Ok(result));
        }

        /// <summary>Submit a leave request.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponseDto<LeaveRequestResponseDto>), 201)]
        public async Task<IActionResult> Create([FromBody] CreateLeaveRequestDto request)
        {
            var result = await _leaveService.CreateAsync(request, GetCurrentUserId());
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponseDto<LeaveRequestResponseDto>.Ok(result, "Leave request submitted."));
        }

        /// <summary>Approve or reject a leave request. [Supervisor/HR]</summary>
        [HttpPost("{id:int}/review")]
        [Authorize(Roles = "HR,Admin,Supervisor")]
        [ProducesResponseType(typeof(ApiResponseDto<LeaveRequestResponseDto>), 200)]
        public async Task<IActionResult> Review([FromRoute] int id, [FromBody] LeaveReviewDto request)
        {
            var result = await _leaveService.ReviewAsync(id, request, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<LeaveRequestResponseDto>.Ok(result, $"Leave request {request.Action}d."));
        }

        /// <summary>Cancel a pending leave request.</summary>
        [HttpPost("{id:int}/cancel")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        public async Task<IActionResult> Cancel([FromRoute] int id)
        {
            await _leaveService.CancelAsync(id, GetCurrentUserId());
            return Ok(ApiResponseDto<object>.Ok(null!, "Leave request cancelled."));
        }
    }

    // ─── Attendance Controller ─────────────────────────────────────
    [Authorize]
    public class AttendanceController : BaseController
    {
        private readonly IAttendanceService _attendanceService;
        public AttendanceController(IAttendanceService attendanceService) { _attendanceService = attendanceService; }

        /// <summary>Get all attendance records (HR sees all; employees see own).</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponseDto<PagedResponseDto<AttendanceResponseDto>>), 200)]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
            [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null,
            [FromQuery] int? userId = null)
        {
            var result = await _attendanceService.GetAllAsync(page, pageSize, from, to, userId, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<PagedResponseDto<AttendanceResponseDto>>.Ok(result));
        }

        /// <summary>Get current user's attendance.</summary>
        [HttpGet("my")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<AttendanceResponseDto>>), 200)]
        public async Task<IActionResult> GetMy([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            var result = await _attendanceService.GetMyAttendanceAsync(GetCurrentUserId(), from, to);
            return Ok(ApiResponseDto<IEnumerable<AttendanceResponseDto>>.Ok(result));
        }

        /// <summary>Get attendance record by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<AttendanceResponseDto>), 200)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _attendanceService.GetByIdAsync(id, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<AttendanceResponseDto>.Ok(result));
        }

        /// <summary>Check in for today.</summary>
        [HttpPost("check-in")]
        [ProducesResponseType(typeof(ApiResponseDto<AttendanceResponseDto>), 200)]
        public async Task<IActionResult> CheckIn([FromBody] CheckInDto request)
        {
            var result = await _attendanceService.CheckInAsync(GetCurrentUserId(), request);
            return Ok(ApiResponseDto<AttendanceResponseDto>.Ok(result, "Checked in successfully."));
        }

        /// <summary>Check out for today.</summary>
        [HttpPost("check-out")]
        [ProducesResponseType(typeof(ApiResponseDto<AttendanceResponseDto>), 200)]
        public async Task<IActionResult> CheckOut([FromBody] CheckOutDto request)
        {
            var result = await _attendanceService.CheckOutAsync(GetCurrentUserId(), request);
            return Ok(ApiResponseDto<AttendanceResponseDto>.Ok(result, "Checked out successfully."));
        }

        /// <summary>Manually create an attendance record. [HR/Admin]</summary>
        [HttpPost("manual")]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<AttendanceResponseDto>), 201)]
        public async Task<IActionResult> CreateManual([FromBody] CreateAttendanceDto request)
        {
            var result = await _attendanceService.CreateManualAsync(request, GetCurrentUserId());
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponseDto<AttendanceResponseDto>.Ok(result, "Attendance record created."));
        }

        /// <summary>Generate attendance report. [HR/Admin/Supervisor]</summary>
        [HttpGet("report")]
        [Authorize(Roles = "HR,Admin,Supervisor")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<AttendanceReportDto>>), 200)]
        public async Task<IActionResult> GetReport(
            [FromQuery] DateTime from, [FromQuery] DateTime to,
            [FromQuery] string? department = null)
        {
            var result = await _attendanceService.GetAttendanceReportAsync(from, to, department);
            return Ok(ApiResponseDto<IEnumerable<AttendanceReportDto>>.Ok(result));
        }
    }
}
