using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core;
using UserManagement.Services.Validation;

namespace UserManagement.Services
{
    public class UserRegisterRequest : IEmailModel, IPhoneModel, IPersonalInfoModel, IPasswordModel
    {
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }

    public class UserResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; }
    }

    public class UserUpdateRequest : IPhoneModel, IPersonalInfoModel
    {
        public string? PhoneNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }

    public interface IUserService
    {
        Task<UserResponse> RegisterAsync(UserRegisterRequest request);
        Task<UserResponse> UpdateAsync(Guid userId, UserUpdateRequest request);
        Task<UserResponse?> GetByIdAsync(Guid userId);
        Task<PagedResult<UserResponse>> SearchAsync(UserSearchParams searchParams);
    }
}
