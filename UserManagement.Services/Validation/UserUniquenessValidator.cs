using FluentValidation;
using System.Threading.Tasks;
using UserManagement.Core;

namespace UserManagement.Services.Validation
{
    public class UserUniquenessValidator : AbstractValidator<UserRegisterRequest>
    {
        private readonly IUserRepository _userRepository;

        public UserUniquenessValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x).CustomAsync(async (request, context, cancellation) =>
            {
                var existingUser = await _userRepository.GetByEmailOrPhoneActiveOrDeletedAsync(request.Email, request.PhoneNumber);
                if (existingUser != null)
                {
                    if (existingUser.IsDeleted)
                    {
                        context.AddFailure("ExistingAccount", "Account existed but was deleted. Please contact admin to restore your account.");
                        return;
                    }

                    if (existingUser.Email.Equals(request.Email, System.StringComparison.OrdinalIgnoreCase))
                    {
                        context.AddFailure("Email", "Email already exists.");
                    }

                    if (!string.IsNullOrEmpty(request.PhoneNumber) && existingUser.PhoneNumber == request.PhoneNumber)
                    {
                        context.AddFailure("PhoneNumber", "Phone number already exists.");
                    }
                }
            });
        }
    }
}
