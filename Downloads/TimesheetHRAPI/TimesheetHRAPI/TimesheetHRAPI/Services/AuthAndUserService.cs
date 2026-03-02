using TimesheetHRAPI.DTOs.Request;
using TimesheetHRAPI.DTOs.Response;
using TimesheetHRAPI.Exceptions;
using TimesheetHRAPI.Interfaces;
using TimesheetHRAPI.Models;

namespace TimesheetHRAPI.Services
{
    // ─── Auth Service ─────────────────────────────────────────────
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepo, IPasswordService pwdSvc, ITokenService tokenSvc)
        {
            _userRepository = userRepo;
            _passwordService = pwdSvc;
            _tokenService = tokenSvc;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            if (await _userRepository.UsernameExistsAsync(request.Username))
                throw new DuplicateEntityException($"Username '{request.Username}' is already taken.");
            if (await _userRepository.EmailExistsAsync(request.Email))
                throw new DuplicateEntityException($"Email '{request.Email}' is already registered.");

            if (!Enum.TryParse<UserRole>(request.Role, out var role))
                throw new ValidationException($"Invalid role '{request.Role}'. Valid roles: Employee, Supervisor, HR, Admin.");

            var hash = _passwordService.HashPassword(request.Password, out var salt);

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                JobTitle = request.JobTitle,
                Department = request.Department,
                EmployeeId = request.EmployeeId,
                DateOfJoining = request.DateOfJoining,
                Role = role,
                SupervisorId = request.SupervisorId
            };

            var created = await _userRepository.AddAsync(user);
            return BuildAuthResponse(created);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetByUsernameOrEmailAsync(request.UsernameOrEmail)
                ?? throw new UnauthorizedException("Invalid credentials.");

            if (!user.IsActive)
                throw new UnauthorizedException("This account has been deactivated.");

            if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedException("Invalid credentials.");

            return BuildAuthResponse(user);
        }

        private AuthResponseDto BuildAuthResponse(User user) => new()
        {
            Token = _tokenService.GenerateToken(user.Id, user.Username, user.Role.ToString()),
            Expiry = _tokenService.GetTokenExpiry(),
            User = MapToUserResponse(user)
        };

        private static UserResponseDto MapToUserResponse(User u) => new()
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            PhoneNumber = u.PhoneNumber,
            ProfilePicture = u.ProfilePicture,
            JobTitle = u.JobTitle,
            Department = u.Department,
            EmployeeId = u.EmployeeId,
            DateOfJoining = u.DateOfJoining,
            Role = u.Role.ToString(),
            SupervisorId = u.SupervisorId,
            SupervisorName = u.Supervisor != null ? $"{u.Supervisor.FirstName} {u.Supervisor.LastName}" : null,
            IsActive = u.IsActive,
            EmailNotifications = u.EmailNotifications,
            CreatedAt = u.CreatedAt
        };
    }

    // ─── User Service ─────────────────────────────────────────────
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;

        public UserService(IUserRepository userRepo, IPasswordService pwdSvc)
        {
            _userRepository = userRepo;
            _passwordService = pwdSvc;
        }

        public async Task<UserResponseDto> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdWithDetailsAsync(id)
                ?? throw new EntityNotFoundException("User", id);
            return MapToResponse(user);
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllWithDetailsAsync();
            return users.Select(MapToResponse);
        }

        public async Task<UserResponseDto> UpdateAsync(int id, UpdateUserRequestDto request, int requestingUserId, string requestingUserRole)
        {
            var user = await _userRepository.GetByIdAsync(id)
                ?? throw new EntityNotFoundException("User", id);

            var isHR = requestingUserRole is "HR" or "Admin";
            if (id != requestingUserId && !isHR)
                throw new UnauthorizedException("You can only update your own profile.");

            if (request.FirstName != null) user.FirstName = request.FirstName;
            if (request.LastName != null) user.LastName = request.LastName;
            if (request.PhoneNumber != null) user.PhoneNumber = request.PhoneNumber;
            if (request.ProfilePicture != null) user.ProfilePicture = request.ProfilePicture;
            if (request.JobTitle != null) user.JobTitle = request.JobTitle;
            if (request.Department != null && isHR) user.Department = request.Department;
            if (request.EmployeeId != null && isHR) user.EmployeeId = request.EmployeeId;
            if (request.DateOfJoining.HasValue && isHR) user.DateOfJoining = request.DateOfJoining;
            if (request.SupervisorId.HasValue && isHR) user.SupervisorId = request.SupervisorId;
            if (request.EmailNotifications.HasValue) user.EmailNotifications = request.EmailNotifications.Value;
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);
            return MapToResponse(user);
        }

        public async Task DeleteAsync(int id, int requestingUserId, string requestingUserRole)
        {
            var user = await _userRepository.GetByIdAsync(id)
                ?? throw new EntityNotFoundException("User", id);
            var isHR = requestingUserRole is "HR" or "Admin";
            if (id != requestingUserId && !isHR)
                throw new UnauthorizedException("You can only deactivate your own account.");

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordRequestDto request)
        {
            var user = await _userRepository.GetByIdAsync(userId)
                ?? throw new EntityNotFoundException("User", userId);

            if (!_passwordService.VerifyPassword(request.CurrentPassword, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedException("Current password is incorrect.");

            user.PasswordHash = _passwordService.HashPassword(request.NewPassword, out var salt);
            user.PasswordSalt = salt;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
        }

        private static UserResponseDto MapToResponse(User u) => new()
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            PhoneNumber = u.PhoneNumber,
            ProfilePicture = u.ProfilePicture,
            JobTitle = u.JobTitle,
            Department = u.Department,
            EmployeeId = u.EmployeeId,
            DateOfJoining = u.DateOfJoining,
            Role = u.Role.ToString(),
            SupervisorId = u.SupervisorId,
            SupervisorName = u.Supervisor != null ? $"{u.Supervisor.FirstName} {u.Supervisor.LastName}" : null,
            IsActive = u.IsActive,
            EmailNotifications = u.EmailNotifications,
            CreatedAt = u.CreatedAt
        };
    }
}
