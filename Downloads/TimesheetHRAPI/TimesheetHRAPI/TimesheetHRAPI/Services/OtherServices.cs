using TimesheetHRAPI.DTOs.Request;
using TimesheetHRAPI.DTOs.Response;
using TimesheetHRAPI.Exceptions;
using TimesheetHRAPI.Interfaces;
using TimesheetHRAPI.Models;

namespace TimesheetHRAPI.Services
{
    // ─── Project Service ──────────────────────────────────────────
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository) { _projectRepository = projectRepository; }

        public async Task<ProjectResponseDto> GetByIdAsync(int id)
        {
            var p = await _projectRepository.GetByIdAsync(id) ?? throw new EntityNotFoundException("Project", id);
            return MapToResponse(p);
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync(bool activeOnly)
        {
            var projects = activeOnly
                ? await _projectRepository.GetActiveProjectsAsync()
                : await _projectRepository.GetAllAsync();
            return projects.Select(MapToResponse);
        }

        public async Task<ProjectResponseDto> CreateAsync(CreateProjectDto request)
        {
            if (await _projectRepository.CodeExistsAsync(request.Code))
                throw new DuplicateEntityException($"Project code '{request.Code}' already exists.");

            if (!Enum.TryParse<ProjectStatus>(request.Status, out var status))
                throw new ValidationException($"Invalid status '{request.Status}'.");

            var project = new Project
            {
                Name = request.Name,
                Code = request.Code.ToUpper(),
                Description = request.Description,
                ClientName = request.ClientName,
                Status = status,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                BudgetHours = request.BudgetHours
            };

            var created = await _projectRepository.AddAsync(project);
            return MapToResponse(created);
        }

        public async Task<ProjectResponseDto> UpdateAsync(int id, UpdateProjectDto request)
        {
            var p = await _projectRepository.GetByIdAsync(id) ?? throw new EntityNotFoundException("Project", id);
            if (request.Name != null) p.Name = request.Name;
            if (request.Description != null) p.Description = request.Description;
            if (request.ClientName != null) p.ClientName = request.ClientName;
            if (request.Status != null && Enum.TryParse<ProjectStatus>(request.Status, out var s)) p.Status = s;
            if (request.StartDate.HasValue) p.StartDate = request.StartDate;
            if (request.EndDate.HasValue) p.EndDate = request.EndDate;
            if (request.BudgetHours.HasValue) p.BudgetHours = request.BudgetHours;
            if (request.IsActive.HasValue) p.IsActive = request.IsActive.Value;
            p.UpdatedAt = DateTime.UtcNow;
            await _projectRepository.UpdateAsync(p);
            return MapToResponse(p);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _projectRepository.ExistsAsync(id)) throw new EntityNotFoundException("Project", id);
            await _projectRepository.DeleteAsync(id);
        }

        private static ProjectResponseDto MapToResponse(Project p) => new()
        {
            Id = p.Id, Name = p.Name, Code = p.Code, Description = p.Description,
            ClientName = p.ClientName, Status = p.Status.ToString(),
            StartDate = p.StartDate, EndDate = p.EndDate, BudgetHours = p.BudgetHours,
            TotalLoggedHours = p.TimesheetEntries.Sum(e => e.HoursWorked),
            IsActive = p.IsActive, CreatedAt = p.CreatedAt
        };
    }

    // ─── OvertimeRule Service ─────────────────────────────────────
    public class OvertimeRuleService : IOvertimeRuleService
    {
        private readonly IOvertimeRuleRepository _ruleRepository;
        private readonly ITimesheetEntryRepository _entryRepository;

        public OvertimeRuleService(IOvertimeRuleRepository ruleRepo, ITimesheetEntryRepository entryRepo)
        { _ruleRepository = ruleRepo; _entryRepository = entryRepo; }

        public async Task<OvertimeRuleResponseDto> GetByIdAsync(int id)
        {
            var r = await _ruleRepository.GetByIdAsync(id) ?? throw new EntityNotFoundException("OvertimeRule", id);
            return MapToResponse(r);
        }

        public async Task<IEnumerable<OvertimeRuleResponseDto>> GetAllAsync() =>
            (await _ruleRepository.GetAllAsync()).Select(MapToResponse);

        public async Task<OvertimeRuleResponseDto?> GetActiveRuleAsync(string? department)
        {
            var r = await _ruleRepository.GetActiveRuleAsync(department);
            return r == null ? null : MapToResponse(r);
        }

        public async Task<OvertimeRuleResponseDto> CreateAsync(CreateOvertimeRuleDto request)
        {
            if (!Enum.TryParse<OvertimeCalculationType>(request.CalculationType, out var calcType))
                throw new ValidationException($"Invalid calculation type '{request.CalculationType}'. Use: Daily, Weekly.");

            var rule = new OvertimeRule
            {
                Name = request.Name,
                Description = request.Description,
                CalculationType = calcType,
                StandardHoursPerDay = request.StandardHoursPerDay,
                StandardHoursPerWeek = request.StandardHoursPerWeek,
                OvertimeMultiplier = request.OvertimeMultiplier,
                DoubleTimeMultiplier = request.DoubleTimeMultiplier,
                DoubleTimeThresholdHours = request.DoubleTimeThresholdHours,
                ApplicableDepartment = request.ApplicableDepartment,
                EffectiveFrom = request.EffectiveFrom,
                EffectiveTo = request.EffectiveTo
            };
            return MapToResponse(await _ruleRepository.AddAsync(rule));
        }

        public async Task<OvertimeRuleResponseDto> UpdateAsync(int id, UpdateOvertimeRuleDto request)
        {
            var r = await _ruleRepository.GetByIdAsync(id) ?? throw new EntityNotFoundException("OvertimeRule", id);
            if (request.Name != null) r.Name = request.Name;
            if (request.Description != null) r.Description = request.Description;
            if (request.StandardHoursPerDay.HasValue) r.StandardHoursPerDay = request.StandardHoursPerDay.Value;
            if (request.StandardHoursPerWeek.HasValue) r.StandardHoursPerWeek = request.StandardHoursPerWeek.Value;
            if (request.OvertimeMultiplier.HasValue) r.OvertimeMultiplier = request.OvertimeMultiplier.Value;
            if (request.DoubleTimeMultiplier.HasValue) r.DoubleTimeMultiplier = request.DoubleTimeMultiplier.Value;
            if (request.DoubleTimeThresholdHours.HasValue) r.DoubleTimeThresholdHours = request.DoubleTimeThresholdHours.Value;
            if (request.ApplicableDepartment != null) r.ApplicableDepartment = request.ApplicableDepartment;
            if (request.IsActive.HasValue) r.IsActive = request.IsActive.Value;
            if (request.EffectiveTo.HasValue) r.EffectiveTo = request.EffectiveTo;
            r.UpdatedAt = DateTime.UtcNow;
            return MapToResponse(await _ruleRepository.UpdateAsync(r));
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _ruleRepository.ExistsAsync(id)) throw new EntityNotFoundException("OvertimeRule", id);
            await _ruleRepository.DeleteAsync(id);
        }

        public async Task<decimal> CalculateOvertimeAsync(int userId, decimal hoursWorked, DateTime date, string? department)
        {
            var rule = await _ruleRepository.GetActiveRuleAsync(department);
            if (rule == null) return Math.Max(0, hoursWorked - 8m);

            if (rule.CalculationType == OvertimeCalculationType.Daily)
                return Math.Max(0, hoursWorked - rule.StandardHoursPerDay);

            // Weekly: sum hours for the week
            var weekStart = date.AddDays(-(int)date.DayOfWeek);
            var weekEnd = weekStart.AddDays(6);
            var weekEntries = await _entryRepository.GetByUserIdAndDateRangeAsync(userId, weekStart, weekEnd);
            var weeklyTotal = weekEntries.Sum(e => e.HoursWorked) + hoursWorked;
            return Math.Max(0, weeklyTotal - rule.StandardHoursPerWeek);
        }

        private static OvertimeRuleResponseDto MapToResponse(OvertimeRule r) => new()
        {
            Id = r.Id, Name = r.Name, Description = r.Description,
            CalculationType = r.CalculationType.ToString(),
            StandardHoursPerDay = r.StandardHoursPerDay, StandardHoursPerWeek = r.StandardHoursPerWeek,
            OvertimeMultiplier = r.OvertimeMultiplier, DoubleTimeMultiplier = r.DoubleTimeMultiplier,
            DoubleTimeThresholdHours = r.DoubleTimeThresholdHours,
            ApplicableDepartment = r.ApplicableDepartment,
            IsActive = r.IsActive, EffectiveFrom = r.EffectiveFrom, EffectiveTo = r.EffectiveTo,
            CreatedAt = r.CreatedAt
        };
    }

    // ─── Leave Request Service ────────────────────────────────────
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepository _leaveRepo;

        public LeaveRequestService(ILeaveRequestRepository leaveRepo) { _leaveRepo = leaveRepo; }

        public async Task<LeaveRequestResponseDto> GetByIdAsync(int id, int userId, string role)
        {
            var lr = await _leaveRepo.GetByIdAsync(id) ?? throw new EntityNotFoundException("LeaveRequest", id);
            if (lr.UserId != userId && role is not ("HR" or "Admin" or "Supervisor"))
                throw new UnauthorizedException();
            return MapToResponse(lr);
        }

        public async Task<PagedResponseDto<LeaveRequestResponseDto>> GetAllAsync(int page, int pageSize, string? status,
            int? userId, int requestingUserId, string role)
        {
            var isHR = role is "HR" or "Admin";
            int? filterUser = isHR ? userId : requestingUserId;

            var items = await _leaveRepo.GetAllWithDetailsAsync(page, pageSize, status, filterUser);
            var total = await _leaveRepo.GetCountAsync(status, filterUser);

            return new PagedResponseDto<LeaveRequestResponseDto>
            {
                Items = items.Select(MapToResponse).ToList(),
                TotalCount = total, Page = page, PageSize = pageSize
            };
        }

        public async Task<IEnumerable<LeaveRequestResponseDto>> GetMyRequestsAsync(int userId)
        {
            var requests = await _leaveRepo.GetByUserIdAsync(userId);
            return requests.Select(MapToResponse);
        }

        public async Task<LeaveRequestResponseDto> CreateAsync(CreateLeaveRequestDto request, int userId)
        {
            if (!Enum.TryParse<LeaveType>(request.LeaveType, out var lt))
                throw new ValidationException($"Invalid leave type '{request.LeaveType}'.");

            if (request.EndDate < request.StartDate)
                throw new ValidationException("End date must be after start date.");

            var totalDays = (decimal)(request.EndDate - request.StartDate).TotalDays + 1;
            if (request.IsHalfDay) totalDays = 0.5m;

            var lr = new LeaveRequest
            {
                UserId = userId,
                LeaveType = lt,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalDays = totalDays,
                Reason = request.Reason,
                IsHalfDay = request.IsHalfDay,
                Status = LeaveStatus.Pending
            };

            return MapToResponse(await _leaveRepo.AddAsync(lr));
        }

        public async Task<LeaveRequestResponseDto> ReviewAsync(int id, LeaveReviewDto request, int reviewerId, string reviewerRole)
        {
            if (reviewerRole is not ("HR" or "Admin" or "Supervisor"))
                throw new UnauthorizedException("Only HR or supervisors can review leave requests.");

            var lr = await _leaveRepo.GetByIdAsync(id) ?? throw new EntityNotFoundException("LeaveRequest", id);
            if (lr.Status != LeaveStatus.Pending)
                throw new BusinessRuleException("Only pending requests can be reviewed.");

            lr.Status = request.Action.ToLower() switch
            {
                "approve" => LeaveStatus.Approved,
                "reject" => LeaveStatus.Rejected,
                _ => throw new ValidationException("Invalid action. Use: Approve, Reject.")
            };

            lr.ReviewedById = reviewerId;
            lr.ReviewerComments = request.Comments;
            lr.ReviewedAt = DateTime.UtcNow;
            lr.UpdatedAt = DateTime.UtcNow;

            return MapToResponse(await _leaveRepo.UpdateAsync(lr));
        }

        public async Task CancelAsync(int id, int userId)
        {
            var lr = await _leaveRepo.GetByIdAsync(id) ?? throw new EntityNotFoundException("LeaveRequest", id);
            if (lr.UserId != userId) throw new UnauthorizedException();
            if (lr.Status == LeaveStatus.Approved)
                throw new BusinessRuleException("Cannot cancel an already approved leave. Contact HR.");

            lr.Status = LeaveStatus.Cancelled;
            lr.UpdatedAt = DateTime.UtcNow;
            await _leaveRepo.UpdateAsync(lr);
        }

        private static LeaveRequestResponseDto MapToResponse(LeaveRequest l) => new()
        {
            Id = l.Id, UserId = l.UserId,
            EmployeeName = l.Employee != null ? $"{l.Employee.FirstName} {l.Employee.LastName}" : "",
            LeaveType = l.LeaveType.ToString(), StartDate = l.StartDate, EndDate = l.EndDate,
            TotalDays = l.TotalDays, Reason = l.Reason, Status = l.Status.ToString(),
            ReviewerComments = l.ReviewerComments, ReviewedById = l.ReviewedById,
            ReviewedByName = l.ReviewedBy != null ? $"{l.ReviewedBy.FirstName} {l.ReviewedBy.LastName}" : null,
            ReviewedAt = l.ReviewedAt, IsHalfDay = l.IsHalfDay,
            CreatedAt = l.CreatedAt, UpdatedAt = l.UpdatedAt
        };
    }

    // ─── Attendance Service ───────────────────────────────────────
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly IUserRepository _userRepo;

        public AttendanceService(IAttendanceRepository attendanceRepo, IUserRepository userRepo)
        { _attendanceRepo = attendanceRepo; _userRepo = userRepo; }

        public async Task<AttendanceResponseDto> GetByIdAsync(int id, int userId, string role)
        {
            var a = await _attendanceRepo.GetByIdAsync(id) ?? throw new EntityNotFoundException("Attendance", id);
            if (a.UserId != userId && role is not ("HR" or "Admin" or "Supervisor"))
                throw new UnauthorizedException();
            return MapToResponse(a);
        }

        public async Task<PagedResponseDto<AttendanceResponseDto>> GetAllAsync(int page, int pageSize, DateTime? from,
            DateTime? to, int? userId, int requestingUserId, string role)
        {
            var isHR = role is "HR" or "Admin";
            int? filterUser = isHR ? userId : requestingUserId;

            var items = await _attendanceRepo.GetAllWithDetailsAsync(page, pageSize, from, to, filterUser);
            var total = await _attendanceRepo.GetCountAsync(from, to, filterUser);

            return new PagedResponseDto<AttendanceResponseDto>
            {
                Items = items.Select(MapToResponse).ToList(),
                TotalCount = total, Page = page, PageSize = pageSize
            };
        }

        public async Task<IEnumerable<AttendanceResponseDto>> GetMyAttendanceAsync(int userId, DateTime? from, DateTime? to)
        {
            var f = from ?? DateTime.UtcNow.AddDays(-30);
            var t = to ?? DateTime.UtcNow;
            var records = await _attendanceRepo.GetByUserIdAndDateRangeAsync(userId, f, t);
            return records.Select(MapToResponse);
        }

        public async Task<AttendanceResponseDto> CheckInAsync(int userId, CheckInDto request)
        {
            var today = DateTime.UtcNow.Date;
            var existing = await _attendanceRepo.GetByUserAndDateAsync(userId, today);
            if (existing != null) throw new BusinessRuleException("Already checked in today.");

            var now = DateTime.UtcNow.TimeOfDay;
            var attendance = new Attendance
            {
                UserId = userId,
                Date = today,
                CheckIn = now,
                Status = AttendanceStatus.Present,
                Notes = request.Notes
            };

            return MapToResponse(await _attendanceRepo.AddAsync(attendance));
        }

        public async Task<AttendanceResponseDto> CheckOutAsync(int userId, CheckOutDto request)
        {
            var today = DateTime.UtcNow.Date;
            var attendance = await _attendanceRepo.GetByUserAndDateAsync(userId, today)
                ?? throw new BusinessRuleException("No check-in record found for today.");

            if (attendance.CheckOut.HasValue)
                throw new BusinessRuleException("Already checked out today.");

            var now = DateTime.UtcNow.TimeOfDay;
            attendance.CheckOut = now;
            attendance.HoursWorked = (decimal)(now - attendance.CheckIn!.Value).TotalHours;
            attendance.Notes = request.Notes ?? attendance.Notes;
            attendance.UpdatedAt = DateTime.UtcNow;

            return MapToResponse(await _attendanceRepo.UpdateAsync(attendance));
        }

        public async Task<AttendanceResponseDto> CreateManualAsync(CreateAttendanceDto request, int hrUserId)
        {
            var existing = await _attendanceRepo.GetByUserAndDateAsync(request.UserId, request.Date);
            if (existing != null) throw new DuplicateEntityException("Attendance record already exists for this date.");

            if (!Enum.TryParse<AttendanceStatus>(request.Status, out var status))
                throw new ValidationException($"Invalid status '{request.Status}'.");

            TimeSpan? cin = null, cout = null;
            if (!string.IsNullOrEmpty(request.CheckIn) && TimeSpan.TryParse(request.CheckIn, out var ci)) cin = ci;
            if (!string.IsNullOrEmpty(request.CheckOut) && TimeSpan.TryParse(request.CheckOut, out var co)) cout = co;

            decimal? hours = (cin.HasValue && cout.HasValue)
                ? (decimal)(cout.Value - cin.Value).TotalHours : null;

            var attendance = new Attendance
            {
                UserId = request.UserId,
                Date = request.Date.Date,
                CheckIn = cin,
                CheckOut = cout,
                HoursWorked = hours,
                Status = status,
                Notes = request.Notes,
                IsManualEntry = true,
                CreatedByHRId = hrUserId
            };

            return MapToResponse(await _attendanceRepo.AddAsync(attendance));
        }

        public async Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(DateTime from, DateTime to, string? department)
        {
            var all = await _attendanceRepo.GetAllWithDetailsAsync(1, int.MaxValue, from, to, null);

            return all
                .GroupBy(a => a.UserId)
                .Select(g => new AttendanceReportDto
                {
                    UserId = g.Key,
                    EmployeeName = g.First().Employee != null
                        ? $"{g.First().Employee.FirstName} {g.First().Employee.LastName}" : "",
                    PresentDays = g.Count(a => a.Status == AttendanceStatus.Present),
                    AbsentDays = g.Count(a => a.Status == AttendanceStatus.Absent),
                    LateDays = g.Count(a => a.Status == AttendanceStatus.Late),
                    LeaveDays = g.Count(a => a.Status == AttendanceStatus.OnLeave),
                    TotalHoursWorked = g.Sum(a => a.HoursWorked ?? 0)
                });
        }

        private static AttendanceResponseDto MapToResponse(Attendance a) => new()
        {
            Id = a.Id, UserId = a.UserId,
            EmployeeName = a.Employee != null ? $"{a.Employee.FirstName} {a.Employee.LastName}" : "",
            Date = a.Date, CheckIn = a.CheckIn?.ToString(@"hh\:mm"),
            CheckOut = a.CheckOut?.ToString(@"hh\:mm"),
            HoursWorked = a.HoursWorked, Status = a.Status.ToString(),
            Notes = a.Notes, IsManualEntry = a.IsManualEntry, CreatedAt = a.CreatedAt
        };
    }
}
