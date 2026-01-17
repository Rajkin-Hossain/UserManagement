using FluentValidation;
using UserManagement.Services.Validation;

namespace UserManagement.Services
{
    public class UserUpdateRequestValidator : AbstractValidator<UserUpdateRequest>
    {
        public UserUpdateRequestValidator()
        {
            Include(new PhoneValidator());
            Include(new PersonalInfoValidator());
        }
    }
}
