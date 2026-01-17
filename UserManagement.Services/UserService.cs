using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Core;
using BCrypt.Net;
using FluentValidation;

using Microsoft.Extensions.Logging;

namespace UserManagement.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEnumerable<IValidator<UserRegisterRequest>> _registerValidators;
        private readonly IEnumerable<IValidator<UserUpdateRequest>> _updateValidators;
        private readonly IValidator<(Guid UserId, UserUpdateRequest Request)> _updateUniquenessValidator;
        private readonly ILogger<UserService> _logger;
        private readonly IEmailService _emailService;

        public UserService(
            IUserRepository userRepository, 
            IEnumerable<IValidator<UserRegisterRequest>> registerValidators,
            IEnumerable<IValidator<UserUpdateRequest>> updateValidators,
            IValidator<(Guid UserId, UserUpdateRequest Request)> updateUniquenessValidator,
            ILogger<UserService> logger,
            IEmailService emailService)
        {
            _userRepository = userRepository;
            _registerValidators = registerValidators;
            _updateValidators = updateValidators;
            _updateUniquenessValidator = updateUniquenessValidator;
            _logger = logger;
            _emailService = emailService;
        }

        public async Task<UserResponse> RegisterAsync(UserRegisterRequest request)
        {
            // 1. Data Normalization
            request.Email = request.Email.Trim().ToLowerInvariant();
            if (!string.IsNullOrEmpty(request.PhoneNumber))
            {
                request.PhoneNumber = request.PhoneNumber.Trim();
            }

            // 2. Validation Execution (Aggregates all registered validators for the type)
            var context = new ValidationContext<UserRegisterRequest>(request);
            var validationFailures = new List<FluentValidation.Results.ValidationFailure>();

            foreach (var validator in _registerValidators)
            {
                var result = await validator.ValidateAsync(context);
                if (!result.IsValid)
                {
                    validationFailures.AddRange(result.Errors);
                }
            }

            if (validationFailures.Any())
            {
                throw new ValidationException(validationFailures);
            }

            // 3. Create User Entity
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DisplayName = request.DisplayName ?? $"{request.FirstName} {request.LastName}",
                DateOfBirth = request.DateOfBirth,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Roles = new List<string> { "User" },
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            // 4. Save and Return
            await _userRepository.AddAsync(user);

            // 5. Send Welcome Email
            try
            {
                await _emailService.SendEmailAsync(user.Email, "Welcome to UserManagement", $"<h1>Welcome {user.DisplayName}!</h1><p>Your account has been successfully created.</p>");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send welcome email to {Email}", user.Email);
            }

            return MapToResponse(user);
        }

        public async Task<UserResponse> UpdateAsync(Guid userId, UserUpdateRequest request)
        {
            // 1. Fetch User
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // 2. Data Normalization
            if (!string.IsNullOrEmpty(request.PhoneNumber))
            {
                request.PhoneNumber = request.PhoneNumber.Trim();
            }

            // 3. Validation Execution
            var validationFailures = new List<FluentValidation.Results.ValidationFailure>();
            var context = new ValidationContext<UserUpdateRequest>(request);

            foreach (var validator in _updateValidators)
            {
                var result = await validator.ValidateAsync(context);
                if (!result.IsValid) validationFailures.AddRange(result.Errors);
            }

            // Cross-field/DB Uniqueness Validation
            var uniquenessResult = await _updateUniquenessValidator.ValidateAsync((userId, request));
            if (!uniquenessResult.IsValid) validationFailures.AddRange(uniquenessResult.Errors);

            if (validationFailures.Any())
            {
                throw new ValidationException(validationFailures);
            }

            // 4. Update User Entity
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.PhoneNumber;
            user.DisplayName = request.DisplayName ?? $"{request.FirstName} {request.LastName}";
            user.DateOfBirth = request.DateOfBirth;
            user.UpdatedAt = DateTime.UtcNow;

            // 5. Save and Return
            await _userRepository.UpdateAsync(user);

            return MapToResponse(user);
        }

        public async Task<UserResponse?> GetByIdAsync(Guid userId)
        {
            _logger.LogInformation("Data view access: Fetching personal data for User ID {UserId}", userId);
            
            var user = await _userRepository.GetByIdAsync(userId);
            return user != null ? MapToResponse(user) : null;
        }

        public async Task<PagedResult<UserResponse>> SearchAsync(UserSearchParams searchParams)
        {
            var pagedEntities = await _userRepository.SearchAsync(searchParams);
            
            return new PagedResult<UserResponse>
            {
                Items = pagedEntities.Items.Select(MapToResponse),
                TotalCount = pagedEntities.TotalCount,
                PageIndex = pagedEntities.PageIndex,
                PageSize = pagedEntities.PageSize
            };
        }

        private UserResponse MapToResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DisplayName = user.DisplayName,
                DateOfBirth = user.DateOfBirth,
                Roles = user.Roles,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
