namespace TimesheetHRAPI.Models
{
    public enum LeaveType { Annual, Sick, Maternity, Paternity, Unpaid, Emergency, Other }
    public enum LeaveStatus { Pending, Approved, Rejected, Cancelled }

    public class LeaveRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

        // Workflow
        public string? ReviewerComments { get; set; }
        public int? ReviewedById { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public bool IsHalfDay { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public User Employee { get; set; } = null!;
        public User? ReviewedBy { get; set; }
    }
}
