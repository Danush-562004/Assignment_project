using Microsoft.EntityFrameworkCore;
using TimesheetHRAPI.Data;
using TimesheetHRAPI.Interfaces;
using TimesheetHRAPI.Models;

namespace TimesheetHRAPI.Repositories
{
    // ─── User Repository ──────────────────────────────────────────
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetByUsernameAsync(string username) =>
            await _dbSet.FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());

        public async Task<User?> GetByEmailAsync(string email) =>
            await _dbSet.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail) =>
            await _dbSet.FirstOrDefaultAsync(u =>
                u.Username.ToLower() == usernameOrEmail.ToLower() ||
                u.Email.ToLower() == usernameOrEmail.ToLower());

        public async Task<User?> GetByIdWithDetailsAsync(int id) =>
            await _dbSet.Include(u => u.Supervisor).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<IEnumerable<User>> GetAllWithDetailsAsync() =>
            await _dbSet.Include(u => u.Supervisor).Where(u => u.IsActive).OrderBy(u => u.FirstName).ToListAsync();

        public async Task<bool> UsernameExistsAsync(string username) =>
            await _dbSet.AnyAsync(u => u.Username.ToLower() == username.ToLower());

        public async Task<bool> EmailExistsAsync(string email) =>
            await _dbSet.AnyAsync(u => u.Email.ToLower() == email.ToLower());
    }

    // ─── Timesheet Repository ─────────────────────────────────────
    public class TimesheetRepository : Repository<Timesheet>, ITimesheetRepository
    {
        public TimesheetRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Timesheet?> GetByIdWithDetailsAsync(int id) =>
            await _dbSet
                .Include(t => t.Employee)
                .Include(t => t.ReviewedBy)
                .Include(t => t.Entries).ThenInclude(e => e.Project)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<IEnumerable<Timesheet>> GetByUserIdAsync(int userId) =>
            await _dbSet
                .Include(t => t.Entries).ThenInclude(e => e.Project)
                .Include(t => t.ReviewedBy)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.PeriodStartDate)
                .ToListAsync();

        public async Task<IEnumerable<Timesheet>> GetPendingReviewAsync(int supervisorId) =>
            await _dbSet
                .Include(t => t.Employee)
                .Include(t => t.Entries)
                .Where(t => t.Status == TimesheetStatus.Submitted &&
                            t.Employee.SupervisorId == supervisorId)
                .OrderBy(t => t.SubmittedAt)
                .ToListAsync();

        public async Task<IEnumerable<Timesheet>> GetAllWithDetailsAsync(int page, int pageSize, string? status, int? userId)
        {
            var query = BuildQuery(status, userId);
            return await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<int> GetCountAsync(string? status, int? userId) =>
            await BuildQuery(status, userId).CountAsync();

        private IQueryable<Timesheet> BuildQuery(string? status, int? userId)
        {
            var q = _dbSet.Include(t => t.Employee).Include(t => t.ReviewedBy).AsQueryable();
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<TimesheetStatus>(status, out var s))
                q = q.Where(t => t.Status == s);
            if (userId.HasValue)
                q = q.Where(t => t.UserId == userId.Value);
            return q.OrderByDescending(t => t.PeriodStartDate);
        }
    }

    // ─── TimesheetEntry Repository ────────────────────────────────
    public class TimesheetEntryRepository : Repository<TimesheetEntry>, ITimesheetEntryRepository
    {
        public TimesheetEntryRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<TimesheetEntry>> GetByTimesheetIdAsync(int timesheetId) =>
            await _dbSet.Include(e => e.Project).Include(e => e.Employee)
                .Where(e => e.TimesheetId == timesheetId).OrderBy(e => e.WorkDate).ToListAsync();

        public async Task<IEnumerable<TimesheetEntry>> GetByUserIdAndDateRangeAsync(int userId, DateTime from, DateTime to) =>
            await _dbSet.Include(e => e.Project)
                .Where(e => e.UserId == userId && e.WorkDate >= from && e.WorkDate <= to)
                .OrderBy(e => e.WorkDate).ToListAsync();

        public async Task<IEnumerable<TimesheetEntry>> GetByProjectIdAsync(int projectId) =>
            await _dbSet.Include(e => e.Employee)
                .Where(e => e.ProjectId == projectId)
                .OrderByDescending(e => e.WorkDate).ToListAsync();
    }

    // ─── Project Repository ───────────────────────────────────────
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context) { }

        public async Task<bool> CodeExistsAsync(string code) =>
            await _dbSet.AnyAsync(p => p.Code.ToLower() == code.ToLower());

        public async Task<IEnumerable<Project>> GetActiveProjectsAsync() =>
            await _dbSet.Where(p => p.IsActive && p.Status == ProjectStatus.Active)
                        .OrderBy(p => p.Name).ToListAsync();
    }

    // ─── OvertimeRule Repository ──────────────────────────────────
    public class OvertimeRuleRepository : Repository<OvertimeRule>, IOvertimeRuleRepository
    {
        public OvertimeRuleRepository(ApplicationDbContext context) : base(context) { }

        public async Task<OvertimeRule?> GetActiveRuleAsync(string? department = null)
        {
            var now = DateTime.UtcNow;
            // Try department-specific first, then fall back to global
            var q = _dbSet.Where(r => r.IsActive && r.EffectiveFrom <= now && (r.EffectiveTo == null || r.EffectiveTo >= now));
            if (!string.IsNullOrEmpty(department))
            {
                var deptRule = await q.Where(r => r.ApplicableDepartment == department).FirstOrDefaultAsync();
                if (deptRule != null) return deptRule;
            }
            return await q.Where(r => r.ApplicableDepartment == null).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<OvertimeRule>> GetActiveRulesAsync() =>
            await _dbSet.Where(r => r.IsActive).OrderBy(r => r.Name).ToListAsync();
    }

    // ─── LeaveRequest Repository ──────────────────────────────────
    public class LeaveRequestRepository : Repository<LeaveRequest>, ILeaveRequestRepository
    {
        public LeaveRequestRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<LeaveRequest>> GetByUserIdAsync(int userId) =>
            await _dbSet.Include(l => l.ReviewedBy)
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.CreatedAt).ToListAsync();

        public async Task<IEnumerable<LeaveRequest>> GetPendingRequestsAsync() =>
            await _dbSet.Include(l => l.Employee)
                .Where(l => l.Status == LeaveStatus.Pending)
                .OrderBy(l => l.CreatedAt).ToListAsync();

        public async Task<IEnumerable<LeaveRequest>> GetAllWithDetailsAsync(int page, int pageSize, string? status, int? userId)
        {
            var q = BuildQuery(status, userId);
            return await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<int> GetCountAsync(string? status, int? userId) =>
            await BuildQuery(status, userId).CountAsync();

        private IQueryable<LeaveRequest> BuildQuery(string? status, int? userId)
        {
            var q = _dbSet.Include(l => l.Employee).Include(l => l.ReviewedBy).AsQueryable();
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<LeaveStatus>(status, out var s))
                q = q.Where(l => l.Status == s);
            if (userId.HasValue)
                q = q.Where(l => l.UserId == userId.Value);
            return q.OrderByDescending(l => l.CreatedAt);
        }
    }

    // ─── Attendance Repository ────────────────────────────────────
    public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Attendance?> GetByUserAndDateAsync(int userId, DateTime date) =>
            await _dbSet.Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.UserId == userId && a.Date.Date == date.Date);

        public async Task<IEnumerable<Attendance>> GetByUserIdAndDateRangeAsync(int userId, DateTime from, DateTime to) =>
            await _dbSet.Include(a => a.Employee)
                .Where(a => a.UserId == userId && a.Date >= from && a.Date <= to)
                .OrderByDescending(a => a.Date).ToListAsync();

        public async Task<IEnumerable<Attendance>> GetByDateAsync(DateTime date) =>
            await _dbSet.Include(a => a.Employee)
                .Where(a => a.Date.Date == date.Date).ToListAsync();

        public async Task<IEnumerable<Attendance>> GetAllWithDetailsAsync(int page, int pageSize, DateTime? from, DateTime? to, int? userId)
        {
            var q = BuildQuery(from, to, userId);
            return await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<int> GetCountAsync(DateTime? from, DateTime? to, int? userId) =>
            await BuildQuery(from, to, userId).CountAsync();

        private IQueryable<Attendance> BuildQuery(DateTime? from, DateTime? to, int? userId)
        {
            var q = _dbSet.Include(a => a.Employee).AsQueryable();
            if (from.HasValue) q = q.Where(a => a.Date >= from.Value);
            if (to.HasValue) q = q.Where(a => a.Date <= to.Value);
            if (userId.HasValue) q = q.Where(a => a.UserId == userId.Value);
            return q.OrderByDescending(a => a.Date);
        }
    }
}
