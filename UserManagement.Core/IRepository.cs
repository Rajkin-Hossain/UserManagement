using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UserManagement.Core
{
    public interface IRepository<TEntity, TKey> where TEntity : IEntity<TKey>
    {
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(TKey id);
    }

    public class UserSearchParams
    {
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool? IsDeactivated { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public bool IsDescending { get; set; }
    }

    public interface IUserRepository : IRepository<User, Guid>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByPhoneNumberAsync(string phoneNumber);
        Task<User?> GetByEmailOrPhoneActiveOrDeletedAsync(string email, string? phoneNumber);
        Task<PagedResult<User>> SearchAsync(UserSearchParams searchParams);
    }
}
