namespace TimesheetHRAPI.Models
{
    public enum AttendanceStatus { Present, Absent, Late, HalfDay, OnLeave, Holiday }

    public class Attendance
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public decimal? HoursWorked { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        public string? Notes { get; set; }
        public bool IsManualEntry { get; set; } = false;
        public int? CreatedByHRId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public User Employee { get; set; } = null!;
        public User? CreatedByHR { get; set; }
    }
}
