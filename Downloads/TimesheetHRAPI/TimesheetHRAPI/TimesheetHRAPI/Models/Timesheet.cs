namespace TimesheetHRAPI.Models
{
    public enum TimesheetStatus { Draft, Submitted, Approved, Rejected, Revision }
    public enum TimesheetPeriod { Daily, Weekly, Monthly }

    /// <summary>
    /// A Timesheet is the container (weekly/monthly report) that groups entries.
    /// </summary>
    public class Timesheet
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public TimesheetPeriod Period { get; set; } = TimesheetPeriod.Weekly;
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }

        // Hours
        public decimal TotalHours { get; set; }
        public decimal OvertimeHours { get; set; }

        // Workflow
        public TimesheetStatus Status { get; set; } = TimesheetStatus.Draft;
        public string? EmployeeNotes { get; set; }
        public string? ReviewerComments { get; set; }
        public int? ReviewedById { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public User Employee { get; set; } = null!;
        public User? ReviewedBy { get; set; }
        public ICollection<TimesheetEntry> Entries { get; set; } = new List<TimesheetEntry>();
    }

    /// <summary>
    /// A single day's work entry within a Timesheet.
    /// </summary>
    public class TimesheetEntry
    {
        public int Id { get; set; }
        public int TimesheetId { get; set; }
        public int UserId { get; set; }
        public DateTime WorkDate { get; set; }
        public TimeSpan? ClockIn { get; set; }
        public TimeSpan? ClockOut { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal OvertimeHours { get; set; }
        public string? TaskDescription { get; set; }
        public string? Notes { get; set; }

        // Project / Task link
        public int? ProjectId { get; set; }
        public string? TaskName { get; set; }

        public bool IsApproved { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public Timesheet Timesheet { get; set; } = null!;
        public User Employee { get; set; } = null!;
        public Project? Project { get; set; }
    }
}
