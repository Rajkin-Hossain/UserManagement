using FluentValidation;
using System;
using System.Threading.Tasks;
using UserManagement.Core;

namespace UserManagement.Services.Validation
{
    public class UpdateUserUniquenessValidator : AbstractValidator<(Guid UserId, UserUpdateRequest Request)>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserUniquenessValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x).CustomAsync(async (tuple, context, cancellation) =>
            {
                if (string.IsNullOrEmpty(tuple.Request.PhoneNumber)) return;

                var existingWithPhone = await _userRepository.GetByPhoneNumberAsync(tuple.Request.PhoneNumber);
                
                if (existingWithPhone != null && existingWithPhone.Id != tuple.UserId)
                {
                    context.AddFailure("PhoneNumber", "Phone number is already in use by another account.");
                }
            });
        }
    }
}
