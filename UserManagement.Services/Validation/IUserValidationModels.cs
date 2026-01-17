using System;

namespace UserManagement.Services.Validation
{
    public interface IEmailModel
    {
        string Email { get; }
    }

    public interface IPhoneModel
    {
        string? PhoneNumber { get; }
    }

    public interface IPersonalInfoModel
    {
        string FirstName { get; }
        string LastName { get; }
        DateTime? DateOfBirth { get; }
    }

    public interface IPasswordModel
    {
        string Password { get; }
        string Email { get; }
        string? PhoneNumber { get; }
    }
}
