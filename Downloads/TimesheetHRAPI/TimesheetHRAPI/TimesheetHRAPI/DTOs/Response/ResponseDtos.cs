namespace TimesheetHRAPI.DTOs.Response
{
    // ─── Generic ─────────────────────────────────────────────────
    public class ApiResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponseDto<T> Ok(T data, string message = "Success") =>
            new() { Success = true, Message = message, Data = data };

        public static ApiResponseDto<T> Fail(string message, List<string>? errors = null) =>
            new() { Success = false, Message = message, Errors = errors };
    }

    public class PagedResponseDto<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    // ─── Auth ─────────────────────────────────────────────────────
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiry { get; set; }
        public UserResponseDto User { get; set; } = null!;
    }

    // ─── User ─────────────────────────────────────────────────────
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string? PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string? EmployeeId { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string Role { get; set; } = string.Empty;
        public int? SupervisorId { get; set; }
        public string? SupervisorName { get; set; }
        public bool IsActive { get; set; }
        public bool EmailNotifications { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ─── Project ──────────────────────────────────────────────────
    public class ProjectResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ClientName { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? BudgetHours { get; set; }
        public decimal TotalLoggedHours { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ─── TimesheetEntry ───────────────────────────────────────────
    public class TimesheetEntryResponseDto
    {
        public int Id { get; set; }
        public int TimesheetId { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime WorkDate { get; set; }
        public string? ClockIn { get; set; }
        public string? ClockOut { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal OvertimeHours { get; set; }
        public string? TaskDescription { get; set; }
        public string? Notes { get; set; }
        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public string? TaskName { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ─── Timesheet ────────────────────────────────────────────────
    public class TimesheetResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        public decimal TotalHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? EmployeeNotes { get; set; }
        public string? ReviewerComments { get; set; }
        public int? ReviewedById { get; set; }
        public string? ReviewedByName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public List<TimesheetEntryResponseDto> Entries { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    // ─── OvertimeRule ─────────────────────────────────────────────
    public class OvertimeRuleResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string CalculationType { get; set; } = string.Empty;
        public decimal StandardHoursPerDay { get; set; }
        public decimal StandardHoursPerWeek { get; set; }
        public decimal OvertimeMultiplier { get; set; }
        public decimal DoubleTimeMultiplier { get; set; }
        public decimal DoubleTimeThresholdHours { get; set; }
        public string? ApplicableDepartment { get; set; }
        public bool IsActive { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ─── LeaveRequest ─────────────────────────────────────────────
    public class LeaveRequestResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ReviewerComments { get; set; }
        public int? ReviewedById { get; set; }
        public string? ReviewedByName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public bool IsHalfDay { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    // ─── Attendance ───────────────────────────────────────────────
    public class AttendanceResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public decimal? HoursWorked { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public bool IsManualEntry { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ─── Reports ──────────────────────────────────────────────────
    public class EmployeeTimesheetSummaryDto
    {
        public int UserId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public decimal TotalHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public int TimesheetsSubmitted { get; set; }
        public int TimesheetsApproved { get; set; }
        public int TimesheetsPending { get; set; }
    }

    public class AttendanceReportDto
    {
        public int UserId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public int LeaveDays { get; set; }
        public decimal TotalHoursWorked { get; set; }
    }
}
