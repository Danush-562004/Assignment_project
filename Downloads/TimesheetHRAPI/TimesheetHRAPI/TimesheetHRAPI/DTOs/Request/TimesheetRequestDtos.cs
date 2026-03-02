using System.ComponentModel.DataAnnotations;

namespace TimesheetHRAPI.DTOs.Request
{
    // ─── Timesheet Entry ──────────────────────────────────────────
    public class CreateTimesheetEntryDto
    {
        [Required] public DateTime WorkDate { get; set; }
        public string? ClockIn { get; set; }   // "HH:mm"
        public string? ClockOut { get; set; }  // "HH:mm"

        [Required][Range(0.1, 24)]
        public decimal HoursWorked { get; set; }
        public string? TaskDescription { get; set; }
        public string? Notes { get; set; }
        public int? ProjectId { get; set; }
        public string? TaskName { get; set; }
    }

    public class UpdateTimesheetEntryDto
    {
        public DateTime? WorkDate { get; set; }
        public string? ClockIn { get; set; }
        public string? ClockOut { get; set; }
        [Range(0.1, 24)] public decimal? HoursWorked { get; set; }
        public string? TaskDescription { get; set; }
        public string? Notes { get; set; }
        public int? ProjectId { get; set; }
        public string? TaskName { get; set; }
    }

    // ─── Timesheet ────────────────────────────────────────────────
    public class CreateTimesheetDto
    {
        [Required] public string Period { get; set; } = "Weekly"; // Daily, Weekly, Monthly
        [Required] public DateTime PeriodStartDate { get; set; }
        [Required] public DateTime PeriodEndDate { get; set; }
        public string? EmployeeNotes { get; set; }
        public List<CreateTimesheetEntryDto> Entries { get; set; } = new();
    }

    public class UpdateTimesheetDto
    {
        public string? EmployeeNotes { get; set; }
    }

    public class TimesheetReviewDto
    {
        [Required] public string Action { get; set; } = string.Empty; // "Approve" | "Reject" | "RequestRevision"
        public string? Comments { get; set; }
    }

    // ─── Project ──────────────────────────────────────────────────
    public class CreateProjectDto
    {
        [Required][MaxLength(200)] public string Name { get; set; } = string.Empty;
        [Required][MaxLength(50)] public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ClientName { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? BudgetHours { get; set; }
    }

    public class UpdateProjectDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ClientName { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? BudgetHours { get; set; }
        public bool? IsActive { get; set; }
    }

    // ─── OvertimeRule ─────────────────────────────────────────────
    public class CreateOvertimeRuleDto
    {
        [Required][MaxLength(100)] public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string CalculationType { get; set; } = "Weekly";
        [Range(1, 24)] public decimal StandardHoursPerDay { get; set; } = 8m;
        [Range(1, 80)] public decimal StandardHoursPerWeek { get; set; } = 40m;
        [Range(1, 5)] public decimal OvertimeMultiplier { get; set; } = 1.5m;
        [Range(1, 5)] public decimal DoubleTimeMultiplier { get; set; } = 2.0m;
        [Range(1, 24)] public decimal DoubleTimeThresholdHours { get; set; } = 12m;
        public string? ApplicableDepartment { get; set; }
        [Required] public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }

    public class UpdateOvertimeRuleDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? StandardHoursPerDay { get; set; }
        public decimal? StandardHoursPerWeek { get; set; }
        public decimal? OvertimeMultiplier { get; set; }
        public decimal? DoubleTimeMultiplier { get; set; }
        public decimal? DoubleTimeThresholdHours { get; set; }
        public string? ApplicableDepartment { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }

    // ─── LeaveRequest ─────────────────────────────────────────────
    public class CreateLeaveRequestDto
    {
        [Required] public string LeaveType { get; set; } = string.Empty;
        [Required] public DateTime StartDate { get; set; }
        [Required] public DateTime EndDate { get; set; }
        [Required] public string Reason { get; set; } = string.Empty;
        public bool IsHalfDay { get; set; } = false;
    }

    public class LeaveReviewDto
    {
        [Required] public string Action { get; set; } = string.Empty; // "Approve" | "Reject"
        public string? Comments { get; set; }
    }

    // ─── Attendance ───────────────────────────────────────────────
    public class CreateAttendanceDto
    {
        [Required] public int UserId { get; set; }
        [Required] public DateTime Date { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public string Status { get; set; } = "Present";
        public string? Notes { get; set; }
    }

    public class CheckInDto
    {
        public string? Notes { get; set; }
    }

    public class CheckOutDto
    {
        public string? Notes { get; set; }
    }
}
