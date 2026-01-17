using FluentValidation;
using UserManagement.Services.Validation;

namespace UserManagement.Services
{
    public class UserRegisterRequestValidator : AbstractValidator<UserRegisterRequest>
    {
        public UserRegisterRequestValidator()
        {
            // Compose using base validators
            Include(new EmailValidator());
            Include(new PhoneValidator());
            Include(new PersonalInfoValidator());
            Include(new PasswordPolicyValidator());
        }
    }
}
