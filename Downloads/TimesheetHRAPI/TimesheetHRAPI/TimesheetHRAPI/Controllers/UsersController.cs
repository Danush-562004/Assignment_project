using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimesheetHRAPI.DTOs.Request;
using TimesheetHRAPI.DTOs.Response;
using TimesheetHRAPI.Interfaces;

namespace TimesheetHRAPI.Controllers
{
    [Authorize]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService) { _userService = userService; }

        /// <summary>Get all users. [HR/Admin only]</summary>
        [HttpGet]
        [Authorize(Roles = "HR,Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<UserResponseDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(ApiResponseDto<IEnumerable<UserResponseDto>>.Ok(users));
        }

        /// <summary>Get current user's profile.</summary>
        [HttpGet("me")]
        [ProducesResponseType(typeof(ApiResponseDto<UserResponseDto>), 200)]
        public async Task<IActionResult> GetMe()
        {
            var user = await _userService.GetByIdAsync(GetCurrentUserId());
            return Ok(ApiResponseDto<UserResponseDto>.Ok(user));
        }

        /// <summary>Get user by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<UserResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return Ok(ApiResponseDto<UserResponseDto>.Ok(user));
        }

        /// <summary>Update user profile.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<UserResponseDto>), 200)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateUserRequestDto request)
        {
            var user = await _userService.UpdateAsync(id, request, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<UserResponseDto>.Ok(user, "Profile updated successfully."));
        }

        /// <summary>Change own password.</summary>
        [HttpPut("me/change-password")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
        {
            await _userService.ChangePasswordAsync(GetCurrentUserId(), request);
            return Ok(ApiResponseDto<object>.Ok(null!, "Password changed successfully."));
        }

        /// <summary>Deactivate user account.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _userService.DeleteAsync(id, GetCurrentUserId(), GetCurrentUserRole());
            return Ok(ApiResponseDto<object>.Ok(null!, "Account deactivated successfully."));
        }
    }
}
