using TimesheetHRAPI.DTOs.Request;
using TimesheetHRAPI.DTOs.Response;

namespace TimesheetHRAPI.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    }

    public interface IUserService
    {
        Task<UserResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> UpdateAsync(int id, UpdateUserRequestDto request, int requestingUserId, string requestingUserRole);
        Task DeleteAsync(int id, int requestingUserId, string requestingUserRole);
        Task ChangePasswordAsync(int userId, ChangePasswordRequestDto request);
    }

    public interface ITimesheetService
    {
        Task<TimesheetResponseDto> GetByIdAsync(int id, int userId, string role);
        Task<PagedResponseDto<TimesheetResponseDto>> GetAllAsync(int page, int pageSize, string? status, int? userId, int requestingUserId, string role);
        Task<IEnumerable<TimesheetResponseDto>> GetMyTimesheetsAsync(int userId);
        Task<TimesheetResponseDto> CreateAsync(CreateTimesheetDto request, int userId);
        Task<TimesheetResponseDto> UpdateAsync(int id, UpdateTimesheetDto request, int userId);
        Task<TimesheetResponseDto> SubmitAsync(int id, int userId);
        Task<TimesheetResponseDto> ReviewAsync(int id, TimesheetReviewDto request, int reviewerId, string reviewerRole);
        Task DeleteAsync(int id, int userId);
    }

    public interface ITimesheetEntryService
    {
        Task<TimesheetEntryResponseDto> GetByIdAsync(int id, int userId, string role);
        Task<IEnumerable<TimesheetEntryResponseDto>> GetByTimesheetIdAsync(int timesheetId, int userId, string role);
        Task<TimesheetEntryResponseDto> AddEntryAsync(int timesheetId, CreateTimesheetEntryDto request, int userId);
        Task<TimesheetEntryResponseDto> UpdateEntryAsync(int entryId, UpdateTimesheetEntryDto request, int userId);
        Task DeleteEntryAsync(int entryId, int userId);
    }

    public interface IProjectService
    {
        Task<ProjectResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<ProjectResponseDto>> GetAllAsync(bool activeOnly);
        Task<ProjectResponseDto> CreateAsync(CreateProjectDto request);
        Task<ProjectResponseDto> UpdateAsync(int id, UpdateProjectDto request);
        Task DeleteAsync(int id);
    }

    public interface IOvertimeRuleService
    {
        Task<OvertimeRuleResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<OvertimeRuleResponseDto>> GetAllAsync();
        Task<OvertimeRuleResponseDto?> GetActiveRuleAsync(string? department);
        Task<OvertimeRuleResponseDto> CreateAsync(CreateOvertimeRuleDto request);
        Task<OvertimeRuleResponseDto> UpdateAsync(int id, UpdateOvertimeRuleDto request);
        Task DeleteAsync(int id);
        Task<decimal> CalculateOvertimeAsync(int userId, decimal hoursWorked, DateTime date, string? department);
    }

    public interface ILeaveRequestService
    {
        Task<LeaveRequestResponseDto> GetByIdAsync(int id, int userId, string role);
        Task<PagedResponseDto<LeaveRequestResponseDto>> GetAllAsync(int page, int pageSize, string? status, int? userId, int requestingUserId, string role);
        Task<IEnumerable<LeaveRequestResponseDto>> GetMyRequestsAsync(int userId);
        Task<LeaveRequestResponseDto> CreateAsync(CreateLeaveRequestDto request, int userId);
        Task<LeaveRequestResponseDto> ReviewAsync(int id, LeaveReviewDto request, int reviewerId, string reviewerRole);
        Task CancelAsync(int id, int userId);
    }

    public interface IAttendanceService
    {
        Task<AttendanceResponseDto> GetByIdAsync(int id, int userId, string role);
        Task<PagedResponseDto<AttendanceResponseDto>> GetAllAsync(int page, int pageSize, DateTime? from, DateTime? to, int? userId, int requestingUserId, string role);
        Task<IEnumerable<AttendanceResponseDto>> GetMyAttendanceAsync(int userId, DateTime? from, DateTime? to);
        Task<AttendanceResponseDto> CheckInAsync(int userId, CheckInDto request);
        Task<AttendanceResponseDto> CheckOutAsync(int userId, CheckOutDto request);
        Task<AttendanceResponseDto> CreateManualAsync(CreateAttendanceDto request, int hrUserId);
        Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(DateTime from, DateTime to, string? department);
    }

    public interface IPasswordService
    {
        string HashPassword(string password, out byte[] salt);
        bool VerifyPassword(string password, string hash, byte[] salt);
    }

    public interface ITokenService
    {
        string GenerateToken(int userId, string username, string role);
        DateTime GetTokenExpiry();
    }
}
