using System.ComponentModel.DataAnnotations;

namespace TimesheetHRAPI.DTOs.Request
{
    public class RegisterRequestDto
    {
        [Required][MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required][EmailAddress][MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required][MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required][MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required][MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string? EmployeeId { get; set; }
        public DateTime? DateOfJoining { get; set; }

        // Role: Employee, Supervisor, HR, Admin (default = Employee)
        public string Role { get; set; } = "Employee";
        public int? SupervisorId { get; set; }
    }

    public class LoginRequestDto
    {
        [Required]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateUserRequestDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string? EmployeeId { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public int? SupervisorId { get; set; }
        public bool? EmailNotifications { get; set; }
    }

    public class ChangePasswordRequestDto
    {
        [Required] public string CurrentPassword { get; set; } = string.Empty;
        [Required][MinLength(6)] public string NewPassword { get; set; } = string.Empty;
    }
}
