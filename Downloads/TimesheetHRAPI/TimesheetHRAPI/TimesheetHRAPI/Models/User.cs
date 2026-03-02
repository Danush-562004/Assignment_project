namespace TimesheetHRAPI.Models
{
    public enum UserRole { Employee, Supervisor, HR, Admin }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

        // Profile
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string? EmployeeId { get; set; }
        public DateTime? DateOfJoining { get; set; }

        // Role & Status
        public UserRole Role { get; set; } = UserRole.Employee;
        public bool IsActive { get; set; } = true;
        public bool EmailNotifications { get; set; } = true;

        // Self-referential supervisor relationship
        public int? SupervisorId { get; set; }
        public User? Supervisor { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<User> Subordinates { get; set; } = new List<User>();
    }
}
