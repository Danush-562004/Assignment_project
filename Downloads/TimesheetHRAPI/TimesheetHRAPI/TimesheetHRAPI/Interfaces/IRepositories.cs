using TimesheetHRAPI.Models;

namespace TimesheetHRAPI.Interfaces
{
    // ─── Generic Repository ───────────────────────────────────────
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }

    // ─── User ─────────────────────────────────────────────────────
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail);
        Task<User?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<User>> GetAllWithDetailsAsync();
        Task<bool> UsernameExistsAsync(string username);
        Task<bool> EmailExistsAsync(string email);
    }

    // ─── Timesheet ────────────────────────────────────────────────
    public interface ITimesheetRepository : IRepository<Timesheet>
    {
        Task<Timesheet?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Timesheet>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Timesheet>> GetPendingReviewAsync(int supervisorId);
        Task<IEnumerable<Timesheet>> GetAllWithDetailsAsync(int page, int pageSize, string? status, int? userId);
        Task<int> GetCountAsync(string? status, int? userId);
    }

    // ─── TimesheetEntry ───────────────────────────────────────────
    public interface ITimesheetEntryRepository : IRepository<TimesheetEntry>
    {
        Task<IEnumerable<TimesheetEntry>> GetByTimesheetIdAsync(int timesheetId);
        Task<IEnumerable<TimesheetEntry>> GetByUserIdAndDateRangeAsync(int userId, DateTime from, DateTime to);
        Task<IEnumerable<TimesheetEntry>> GetByProjectIdAsync(int projectId);
    }

    // ─── Project ──────────────────────────────────────────────────
    public interface IProjectRepository : IRepository<Project>
    {
        Task<bool> CodeExistsAsync(string code);
        Task<IEnumerable<Project>> GetActiveProjectsAsync();
    }

    // ─── OvertimeRule ─────────────────────────────────────────────
    public interface IOvertimeRuleRepository : IRepository<OvertimeRule>
    {
        Task<OvertimeRule?> GetActiveRuleAsync(string? department = null);
        Task<IEnumerable<OvertimeRule>> GetActiveRulesAsync();
    }

    // ─── LeaveRequest ─────────────────────────────────────────────
    public interface ILeaveRequestRepository : IRepository<LeaveRequest>
    {
        Task<IEnumerable<LeaveRequest>> GetByUserIdAsync(int userId);
        Task<IEnumerable<LeaveRequest>> GetPendingRequestsAsync();
        Task<IEnumerable<LeaveRequest>> GetAllWithDetailsAsync(int page, int pageSize, string? status, int? userId);
        Task<int> GetCountAsync(string? status, int? userId);
    }

    // ─── Attendance ───────────────────────────────────────────────
    public interface IAttendanceRepository : IRepository<Attendance>
    {
        Task<Attendance?> GetByUserAndDateAsync(int userId, DateTime date);
        Task<IEnumerable<Attendance>> GetByUserIdAndDateRangeAsync(int userId, DateTime from, DateTime to);
        Task<IEnumerable<Attendance>> GetByDateAsync(DateTime date);
        Task<IEnumerable<Attendance>> GetAllWithDetailsAsync(int page, int pageSize, DateTime? from, DateTime? to, int? userId);
        Task<int> GetCountAsync(DateTime? from, DateTime? to, int? userId);
    }
}
