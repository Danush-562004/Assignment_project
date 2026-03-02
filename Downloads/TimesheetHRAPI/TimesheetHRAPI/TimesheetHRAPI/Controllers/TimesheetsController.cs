using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimesheetHRAPI.DTOs.Request;
using TimesheetHRAPI.DTOs.Response;
using TimesheetHRAPI.Interfaces;

namespace TimesheetHRAPI.Controllers
{
    [Authorize]
    public class TimesheetsController : BaseController
    {
        private readonly ITimesheetService _timesheetService;
        private readonly ITimesheetEntryService _entryService;

        public TimesheetsController(ITimesheetService timesheetService, ITimesheetEntryService entryService)
        {
            _timesheetService = timesheetService;
            _entryService = entryService;
        }

        // ─── Timesheets ────────────────────────────────────────────

        /// <summary>Get all timesheets with pagination. HR/Supervisors see all; employees see own.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponseDto<PagedResponseDto<TimesheetResponseDto>>), 200)]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
            [FromQuery] string? status = null, [FromQuery] int? userId = null)
        {
            var result = await _timesheetService.GetAllAsync(page, pageSize, status, userId, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<PagedResponseDto<TimesheetResponseDto>>.Ok(result));
        }

        /// <summary>Get current employee's timesheets.</summary>
        [HttpGet("my")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<TimesheetResponseDto>>), 200)]
        public async Task<IActionResult> GetMy()
        {
            var result = await _timesheetService.GetMyTimesheetsAsync(GetCurrentUserId());
            return Ok(ApiResponseDto<IEnumerable<TimesheetResponseDto>>.Ok(result));
        }

        /// <summary>Get timesheet by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<TimesheetResponseDto>), 200)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _timesheetService.GetByIdAsync(id, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<TimesheetResponseDto>.Ok(result));
        }

        /// <summary>Create a new timesheet (with optional entries).</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponseDto<TimesheetResponseDto>), 201)]
        public async Task<IActionResult> Create([FromBody] CreateTimesheetDto request)
        {
            var result = await _timesheetService.CreateAsync(request, GetCurrentUserId());
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponseDto<TimesheetResponseDto>.Ok(result, "Timesheet created successfully."));
        }

        /// <summary>Update a draft timesheet.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<TimesheetResponseDto>), 200)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateTimesheetDto request)
        {
            var result = await _timesheetService.UpdateAsync(id, request, GetCurrentUserId());
            return Ok(ApiResponseDto<TimesheetResponseDto>.Ok(result, "Timesheet updated."));
        }

        /// <summary>Submit timesheet for review.</summary>
        [HttpPost("{id:int}/submit")]
        [ProducesResponseType(typeof(ApiResponseDto<TimesheetResponseDto>), 200)]
        public async Task<IActionResult> Submit([FromRoute] int id)
        {
            var result = await _timesheetService.SubmitAsync(id, GetCurrentUserId());
            return Ok(ApiResponseDto<TimesheetResponseDto>.Ok(result, "Timesheet submitted for review."));
        }

        /// <summary>Review (Approve/Reject/RequestRevision) a submitted timesheet. [Supervisor/HR]</summary>
        [HttpPost("{id:int}/review")]
        [Authorize(Roles = "HR,Admin,Supervisor")]
        [ProducesResponseType(typeof(ApiResponseDto<TimesheetResponseDto>), 200)]
        public async Task<IActionResult> Review([FromRoute] int id, [FromBody] TimesheetReviewDto request)
        {
            var result = await _timesheetService.ReviewAsync(id, request, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<TimesheetResponseDto>.Ok(result, $"Timesheet {request.Action}d."));
        }

        /// <summary>Delete a draft timesheet.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _timesheetService.DeleteAsync(id, GetCurrentUserId());
            return Ok(ApiResponseDto<object>.Ok(null!, "Timesheet deleted."));
        }

        // ─── Timesheet Entries ─────────────────────────────────────

        /// <summary>Get all entries for a timesheet.</summary>
        [HttpGet("{timesheetId:int}/entries")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<TimesheetEntryResponseDto>>), 200)]
        public async Task<IActionResult> GetEntries([FromRoute] int timesheetId)
        {
            var result = await _entryService.GetByTimesheetIdAsync(timesheetId, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<IEnumerable<TimesheetEntryResponseDto>>.Ok(result));
        }

        /// <summary>Add an entry to an existing timesheet.</summary>
        [HttpPost("{timesheetId:int}/entries")]
        [ProducesResponseType(typeof(ApiResponseDto<TimesheetEntryResponseDto>), 201)]
        public async Task<IActionResult> AddEntry([FromRoute] int timesheetId, [FromBody] CreateTimesheetEntryDto request)
        {
            var result = await _entryService.AddEntryAsync(timesheetId, request, GetCurrentUserId());
            return CreatedAtAction(nameof(GetEntries), new { timesheetId },
                ApiResponseDto<TimesheetEntryResponseDto>.Ok(result, "Entry added."));
        }

        /// <summary>Update a timesheet entry.</summary>
        [HttpPut("{timesheetId:int}/entries/{entryId:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<TimesheetEntryResponseDto>), 200)]
        public async Task<IActionResult> UpdateEntry([FromRoute] int timesheetId, [FromRoute] int entryId,
            [FromBody] UpdateTimesheetEntryDto request)
        {
            var result = await _entryService.UpdateEntryAsync(entryId, request, GetCurrentUserId());
            return Ok(ApiResponseDto<TimesheetEntryResponseDto>.Ok(result, "Entry updated."));
        }

        /// <summary>Delete a timesheet entry.</summary>
        [HttpDelete("{timesheetId:int}/entries/{entryId:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        public async Task<IActionResult> DeleteEntry([FromRoute] int timesheetId, [FromRoute] int entryId)
        {
            await _entryService.DeleteEntryAsync(entryId, GetCurrentUserId());
            return Ok(ApiResponseDto<object>.Ok(null!, "Entry deleted."));
        }
    }
}
