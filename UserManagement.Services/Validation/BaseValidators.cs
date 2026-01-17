using FluentValidation;

namespace UserManagement.Services.Validation
{
    public class EmailValidator : AbstractValidator<IEmailModel>
    {
        public EmailValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }

    public class PhoneValidator : AbstractValidator<IPhoneModel>
    {
        public PhoneValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .Matches(@"^\+8801[3-9]\d{8}$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage("Invalid Bangladesh mobile number format (+8801XXXXXXXXX).");
        }
    }

    public class PersonalInfoValidator : AbstractValidator<IPersonalInfoModel>
    {
        public PersonalInfoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .Length(2, 50).WithMessage("First name must be between 2 and 50 characters.")
                .Matches(@"^[a-zA-Z\s\-']+$").WithMessage("First name can only contain letters, spaces, hyphens and apostrophes.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .Length(2, 50).WithMessage("Last name must be between 2 and 50 characters.")
                .Matches(@"^[a-zA-Z\s\-']+$").WithMessage("Last name can only contain letters, spaces, hyphens and apostrophes.");

            RuleFor(x => x.DateOfBirth)
                .Must(dob => !dob.HasValue || dob.Value <= DateTime.Today.AddYears(-13))
                .WithMessage("User must be at least 13 years old.");
        }
    }

    public class PasswordPolicyValidator : AbstractValidator<IPasswordModel>
    {
        public PasswordPolicyValidator()
        {
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(10).WithMessage("Password must be at least 10 characters long.")
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain at least one number.")
                .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.")
                .Must((model, password) => !ContainsEmailPrefix(password, model.Email))
                .WithMessage("Password must not contain the email prefix.")
                .Must((model, password) => !ContainsPhoneSubstring(password, model.PhoneNumber))
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage("Password must not contain parts of the phone number.");
        }

        private bool ContainsEmailPrefix(string password, string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            var prefix = email.Split('@')[0];
            return prefix.Length >= 3 && password.Contains(prefix, StringComparison.OrdinalIgnoreCase);
        }

        private bool ContainsPhoneSubstring(string password, string? phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber)) return false;
            var numericOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());
            return numericOnly.Length >= 6 && password.Contains(numericOnly.Substring(numericOnly.Length - 6));
        }
    }
}
