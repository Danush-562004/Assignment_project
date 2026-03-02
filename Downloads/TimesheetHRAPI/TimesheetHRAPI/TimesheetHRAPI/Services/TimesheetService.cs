using TimesheetHRAPI.DTOs.Request;
using TimesheetHRAPI.DTOs.Response;
using TimesheetHRAPI.Exceptions;
using TimesheetHRAPI.Interfaces;
using TimesheetHRAPI.Models;

namespace TimesheetHRAPI.Services
{
    public class TimesheetService : ITimesheetService
    {
        private readonly ITimesheetRepository _timesheetRepository;
        private readonly ITimesheetEntryRepository _entryRepository;
        private readonly IOvertimeRuleRepository _overtimeRepo;
        private readonly IUserRepository _userRepository;

        public TimesheetService(ITimesheetRepository timesheetRepo, ITimesheetEntryRepository entryRepo,
            IOvertimeRuleRepository overtimeRepo, IUserRepository userRepo)
        {
            _timesheetRepository = timesheetRepo;
            _entryRepository = entryRepo;
            _overtimeRepo = overtimeRepo;
            _userRepository = userRepo;
        }

        public async Task<TimesheetResponseDto> GetByIdAsync(int id, int userId, string role)
        {
            var ts = await _timesheetRepository.GetByIdWithDetailsAsync(id)
                ?? throw new EntityNotFoundException("Timesheet", id);

            var isHROrSupervisor = role is "HR" or "Admin" or "Supervisor";
            if (ts.UserId != userId && !isHROrSupervisor)
                throw new UnauthorizedException("You can only view your own timesheets.");

            return MapToResponse(ts);
        }

        public async Task<PagedResponseDto<TimesheetResponseDto>> GetAllAsync(int page, int pageSize, string? status,
            int? userId, int requestingUserId, string role)
        {
            var isHR = role is "HR" or "Admin";
            var isSupervisor = role == "Supervisor";

            // Employees can only see their own; supervisors see their team; HR sees all
            int? filterUserId = isHR ? userId : (isSupervisor ? userId : requestingUserId);

            var items = await _timesheetRepository.GetAllWithDetailsAsync(page, pageSize, status, filterUserId);
            var total = await _timesheetRepository.GetCountAsync(status, filterUserId);

            return new PagedResponseDto<TimesheetResponseDto>
            {
                Items = items.Select(MapToResponse).ToList(),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<TimesheetResponseDto>> GetMyTimesheetsAsync(int userId)
        {
            var timesheets = await _timesheetRepository.GetByUserIdAsync(userId);
            return timesheets.Select(MapToResponse);
        }

        public async Task<TimesheetResponseDto> CreateAsync(CreateTimesheetDto request, int userId)
        {
            if (!Enum.TryParse<TimesheetPeriod>(request.Period, out var period))
                throw new ValidationException($"Invalid period '{request.Period}'. Valid: Daily, Weekly, Monthly.");

            if (request.PeriodEndDate < request.PeriodStartDate)
                throw new ValidationException("End date must be after start date.");

            var user = await _userRepository.GetByIdAsync(userId)
                ?? throw new EntityNotFoundException("User", userId);

            // Get overtime rule for this user's department
            var overtimeRule = await _overtimeRepo.GetActiveRuleAsync(user.Department);

            var timesheet = new Timesheet
            {
                UserId = userId,
                Period = period,
                PeriodStartDate = request.PeriodStartDate,
                PeriodEndDate = request.PeriodEndDate,
                EmployeeNotes = request.EmployeeNotes,
                Status = TimesheetStatus.Draft
            };

            // Process entries
            foreach (var entryDto in request.Entries)
            {
                var entry = CreateEntry(entryDto, userId, overtimeRule);
                timesheet.Entries.Add(entry);
            }

            RecalculateTotals(timesheet, overtimeRule);

            var created = await _timesheetRepository.AddAsync(timesheet);
            return MapToResponse(await _timesheetRepository.GetByIdWithDetailsAsync(created.Id) ?? created);
        }

        public async Task<TimesheetResponseDto> UpdateAsync(int id, UpdateTimesheetDto request, int userId)
        {
            var ts = await _timesheetRepository.GetByIdWithDetailsAsync(id)
                ?? throw new EntityNotFoundException("Timesheet", id);

            if (ts.UserId != userId)
                throw new UnauthorizedException("You can only edit your own timesheets.");

            if (ts.Status == TimesheetStatus.Approved)
                throw new BusinessRuleException("Cannot edit an approved timesheet.");

            if (ts.Status == TimesheetStatus.Submitted)
                throw new BusinessRuleException("Cannot edit a submitted timesheet. Recall it first.");

            if (request.EmployeeNotes != null) ts.EmployeeNotes = request.EmployeeNotes;
            ts.UpdatedAt = DateTime.UtcNow;
            ts.Status = TimesheetStatus.Draft;

            await _timesheetRepository.UpdateAsync(ts);
            return MapToResponse(ts);
        }

        public async Task<TimesheetResponseDto> SubmitAsync(int id, int userId)
        {
            var ts = await _timesheetRepository.GetByIdWithDetailsAsync(id)
                ?? throw new EntityNotFoundException("Timesheet", id);

            if (ts.UserId != userId)
                throw new UnauthorizedException("You can only submit your own timesheets.");

            if (ts.Status != TimesheetStatus.Draft && ts.Status != TimesheetStatus.Revision)
                throw new BusinessRuleException($"Timesheet in '{ts.Status}' status cannot be submitted.");

            if (!ts.Entries.Any())
                throw new BusinessRuleException("Cannot submit a timesheet with no entries.");

            ts.Status = TimesheetStatus.Submitted;
            ts.SubmittedAt = DateTime.UtcNow;
            ts.UpdatedAt = DateTime.UtcNow;

            await _timesheetRepository.UpdateAsync(ts);
            return MapToResponse(ts);
        }

        public async Task<TimesheetResponseDto> ReviewAsync(int id, TimesheetReviewDto request, int reviewerId, string reviewerRole)
        {
            var isHROrSupervisor = reviewerRole is "HR" or "Admin" or "Supervisor";
            if (!isHROrSupervisor)
                throw new UnauthorizedException("Only HR personnel or supervisors can review timesheets.");

            var ts = await _timesheetRepository.GetByIdWithDetailsAsync(id)
                ?? throw new EntityNotFoundException("Timesheet", id);

            if (ts.Status != TimesheetStatus.Submitted)
                throw new BusinessRuleException("Only submitted timesheets can be reviewed.");

            ts.Status = request.Action.ToLower() switch
            {
                "approve" => TimesheetStatus.Approved,
                "reject" => TimesheetStatus.Rejected,
                "requestrevision" => TimesheetStatus.Revision,
                _ => throw new ValidationException("Invalid action. Use: Approve, Reject, RequestRevision.")
            };

            // Mark entries as approved if timesheet is approved
            if (ts.Status == TimesheetStatus.Approved)
                foreach (var entry in ts.Entries) entry.IsApproved = true;

            ts.ReviewedById = reviewerId;
            ts.ReviewerComments = request.Comments;
            ts.ReviewedAt = DateTime.UtcNow;
            ts.UpdatedAt = DateTime.UtcNow;

            await _timesheetRepository.UpdateAsync(ts);
            return MapToResponse(ts);
        }

        public async Task DeleteAsync(int id, int userId)
        {
            var ts = await _timesheetRepository.GetByIdAsync(id)
                ?? throw new EntityNotFoundException("Timesheet", id);

            if (ts.UserId != userId)
                throw new UnauthorizedException("You can only delete your own timesheets.");

            if (ts.Status == TimesheetStatus.Approved)
                throw new BusinessRuleException("Cannot delete an approved timesheet.");

            await _timesheetRepository.DeleteAsync(id);
        }

        // ─── Helpers ──────────────────────────────────────────────
        private static TimesheetEntry CreateEntry(CreateTimesheetEntryDto dto, int userId, OvertimeRule? rule)
        {
            TimeSpan? cin = null, cout = null;
            if (!string.IsNullOrEmpty(dto.ClockIn) && TimeSpan.TryParse(dto.ClockIn, out var ci)) cin = ci;
            if (!string.IsNullOrEmpty(dto.ClockOut) && TimeSpan.TryParse(dto.ClockOut, out var co)) cout = co;

            var standardHrs = rule?.StandardHoursPerDay ?? 8m;
            var ot = Math.Max(0, dto.HoursWorked - standardHrs);

            return new TimesheetEntry
            {
                UserId = userId,
                WorkDate = dto.WorkDate,
                ClockIn = cin,
                ClockOut = cout,
                HoursWorked = dto.HoursWorked,
                OvertimeHours = ot,
                TaskDescription = dto.TaskDescription,
                Notes = dto.Notes,
                ProjectId = dto.ProjectId,
                TaskName = dto.TaskName
            };
        }

        private static void RecalculateTotals(Timesheet ts, OvertimeRule? rule)
        {
            ts.TotalHours = ts.Entries.Sum(e => e.HoursWorked);

            // For weekly: if total hours exceed weekly threshold, recalculate OT at week level
            if (rule?.CalculationType == OvertimeCalculationType.Weekly)
            {
                var weeklyStd = rule.StandardHoursPerWeek;
                ts.OvertimeHours = Math.Max(0, ts.TotalHours - weeklyStd);
                // Also check daily OT
                foreach (var e in ts.Entries)
                    e.OvertimeHours = Math.Max(0, e.HoursWorked - rule.StandardHoursPerDay);
            }
            else
            {
                ts.OvertimeHours = ts.Entries.Sum(e => e.OvertimeHours);
            }
        }

        private static TimesheetResponseDto MapToResponse(Timesheet t) => new()
        {
            Id = t.Id,
            UserId = t.UserId,
            EmployeeName = t.Employee != null ? $"{t.Employee.FirstName} {t.Employee.LastName}" : "",
            Period = t.Period.ToString(),
            PeriodStartDate = t.PeriodStartDate,
            PeriodEndDate = t.PeriodEndDate,
            TotalHours = t.TotalHours,
            OvertimeHours = t.OvertimeHours,
            Status = t.Status.ToString(),
            EmployeeNotes = t.EmployeeNotes,
            ReviewerComments = t.ReviewerComments,
            ReviewedById = t.ReviewedById,
            ReviewedByName = t.ReviewedBy != null ? $"{t.ReviewedBy.FirstName} {t.ReviewedBy.LastName}" : null,
            ReviewedAt = t.ReviewedAt,
            SubmittedAt = t.SubmittedAt,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            Entries = t.Entries.Select(e => new TimesheetEntryResponseDto
            {
                Id = e.Id,
                TimesheetId = e.TimesheetId,
                UserId = e.UserId,
                EmployeeName = e.Employee != null ? $"{e.Employee.FirstName} {e.Employee.LastName}" : "",
                WorkDate = e.WorkDate,
                ClockIn = e.ClockIn?.ToString(@"hh\:mm"),
                ClockOut = e.ClockOut?.ToString(@"hh\:mm"),
                HoursWorked = e.HoursWorked,
                OvertimeHours = e.OvertimeHours,
                TaskDescription = e.TaskDescription,
                Notes = e.Notes,
                ProjectId = e.ProjectId,
                ProjectName = e.Project?.Name,
                TaskName = e.TaskName,
                IsApproved = e.IsApproved,
                CreatedAt = e.CreatedAt
            }).ToList()
        };
    }

    // ─── TimesheetEntry Service ───────────────────────────────────
    public class TimesheetEntryService : ITimesheetEntryService
    {
        private readonly ITimesheetEntryRepository _entryRepo;
        private readonly ITimesheetRepository _timesheetRepo;
        private readonly IOvertimeRuleRepository _overtimeRepo;
        private readonly IUserRepository _userRepo;

        public TimesheetEntryService(ITimesheetEntryRepository entryRepo, ITimesheetRepository timesheetRepo,
            IOvertimeRuleRepository overtimeRepo, IUserRepository userRepo)
        {
            _entryRepo = entryRepo;
            _timesheetRepo = timesheetRepo;
            _overtimeRepo = overtimeRepo;
            _userRepo = userRepo;
        }

        public async Task<TimesheetEntryResponseDto> GetByIdAsync(int id, int userId, string role)
        {
            var e = await _entryRepo.GetByIdAsync(id)
                ?? throw new EntityNotFoundException("TimesheetEntry", id);
            if (e.UserId != userId && role is not ("HR" or "Admin" or "Supervisor"))
                throw new UnauthorizedException();
            return MapToResponse(e);
        }

        public async Task<IEnumerable<TimesheetEntryResponseDto>> GetByTimesheetIdAsync(int timesheetId, int userId, string role)
        {
            var ts = await _timesheetRepo.GetByIdAsync(timesheetId)
                ?? throw new EntityNotFoundException("Timesheet", timesheetId);
            if (ts.UserId != userId && role is not ("HR" or "Admin" or "Supervisor"))
                throw new UnauthorizedException();
            var entries = await _entryRepo.GetByTimesheetIdAsync(timesheetId);
            return entries.Select(MapToResponse);
        }

        public async Task<TimesheetEntryResponseDto> AddEntryAsync(int timesheetId, CreateTimesheetEntryDto request, int userId)
        {
            var ts = await _timesheetRepo.GetByIdWithDetailsAsync(timesheetId)
                ?? throw new EntityNotFoundException("Timesheet", timesheetId);
            if (ts.UserId != userId) throw new UnauthorizedException("You can only add entries to your own timesheet.");
            if (ts.Status == TimesheetStatus.Approved) throw new BusinessRuleException("Cannot modify an approved timesheet.");
            if (ts.Status == TimesheetStatus.Submitted) throw new BusinessRuleException("Recall the timesheet before modifying.");

            var user = await _userRepo.GetByIdAsync(userId);
            var rule = await _overtimeRepo.GetActiveRuleAsync(user?.Department);

            TimeSpan? cin = null, cout = null;
            if (!string.IsNullOrEmpty(request.ClockIn) && TimeSpan.TryParse(request.ClockIn, out var ci)) cin = ci;
            if (!string.IsNullOrEmpty(request.ClockOut) && TimeSpan.TryParse(request.ClockOut, out var co)) cout = co;

            var entry = new TimesheetEntry
            {
                TimesheetId = timesheetId,
                UserId = userId,
                WorkDate = request.WorkDate,
                ClockIn = cin,
                ClockOut = cout,
                HoursWorked = request.HoursWorked,
                OvertimeHours = Math.Max(0, request.HoursWorked - (rule?.StandardHoursPerDay ?? 8m)),
                TaskDescription = request.TaskDescription,
                Notes = request.Notes,
                ProjectId = request.ProjectId,
                TaskName = request.TaskName
            };

            var created = await _entryRepo.AddAsync(entry);

            // Recalculate timesheet totals
            ts.TotalHours = ts.Entries.Sum(e => e.HoursWorked) + created.HoursWorked;
            ts.OvertimeHours = Math.Max(0, ts.TotalHours - (rule?.StandardHoursPerWeek ?? 40m));
            ts.UpdatedAt = DateTime.UtcNow;
            await _timesheetRepo.UpdateAsync(ts);

            return MapToResponse(created);
        }

        public async Task<TimesheetEntryResponseDto> UpdateEntryAsync(int entryId, UpdateTimesheetEntryDto request, int userId)
        {
            var e = await _entryRepo.GetByIdAsync(entryId)
                ?? throw new EntityNotFoundException("TimesheetEntry", entryId);
            if (e.UserId != userId) throw new UnauthorizedException();

            var ts = await _timesheetRepo.GetByIdAsync(e.TimesheetId);
            if (ts?.Status == TimesheetStatus.Approved) throw new BusinessRuleException("Cannot modify an approved timesheet.");

            if (request.WorkDate.HasValue) e.WorkDate = request.WorkDate.Value;
            if (request.HoursWorked.HasValue) e.HoursWorked = request.HoursWorked.Value;
            if (request.TaskDescription != null) e.TaskDescription = request.TaskDescription;
            if (request.Notes != null) e.Notes = request.Notes;
            if (request.ProjectId.HasValue) e.ProjectId = request.ProjectId;
            if (request.TaskName != null) e.TaskName = request.TaskName;
            e.UpdatedAt = DateTime.UtcNow;

            await _entryRepo.UpdateAsync(e);
            return MapToResponse(e);
        }

        public async Task DeleteEntryAsync(int entryId, int userId)
        {
            var e = await _entryRepo.GetByIdAsync(entryId)
                ?? throw new EntityNotFoundException("TimesheetEntry", entryId);
            if (e.UserId != userId) throw new UnauthorizedException();

            var ts = await _timesheetRepo.GetByIdAsync(e.TimesheetId);
            if (ts?.Status == TimesheetStatus.Approved) throw new BusinessRuleException("Cannot modify an approved timesheet.");

            await _entryRepo.DeleteAsync(entryId);
        }

        private static TimesheetEntryResponseDto MapToResponse(TimesheetEntry e) => new()
        {
            Id = e.Id,
            TimesheetId = e.TimesheetId,
            UserId = e.UserId,
            EmployeeName = e.Employee != null ? $"{e.Employee.FirstName} {e.Employee.LastName}" : "",
            WorkDate = e.WorkDate,
            ClockIn = e.ClockIn?.ToString(@"hh\:mm"),
            ClockOut = e.ClockOut?.ToString(@"hh\:mm"),
            HoursWorked = e.HoursWorked,
            OvertimeHours = e.OvertimeHours,
            TaskDescription = e.TaskDescription,
            Notes = e.Notes,
            ProjectId = e.ProjectId,
            ProjectName = e.Project?.Name,
            TaskName = e.TaskName,
            IsApproved = e.IsApproved,
            CreatedAt = e.CreatedAt
        };
    }
}
