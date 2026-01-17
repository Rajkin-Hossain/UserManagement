using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using UserManagement.Core;
using Microsoft.Extensions.Options;

namespace UserManagement.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public UserRepository(IOptions<MongoSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _users = database.GetCollection<User>(settings.Value.UserCollectionName);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _users.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _users.Find(u => !u.IsDeleted).ToListAsync();
        }

        public async Task AddAsync(User entity)
        {
            await _users.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(User entity)
        {
            await _users.ReplaceOneAsync(u => u.Id == entity.Id, entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            // Soft delete
            var update = Builders<User>.Update.Set(u => u.IsDeleted, true);
            await _users.UpdateOneAsync(u => u.Id == id, update);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _users.Find(u => u.Email == email && !u.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<User?> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _users.Find(u => u.PhoneNumber == phoneNumber && !u.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<User?> GetByEmailOrPhoneActiveOrDeletedAsync(string email, string? phoneNumber)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Email, email);
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                filter = Builders<User>.Filter.Or(filter, Builders<User>.Filter.Eq(u => u.PhoneNumber, phoneNumber));
            }
            return await _users.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<PagedResult<User>> SearchAsync(UserSearchParams searchParams)
        {
            var filterBuilder = Builders<User>.Filter;
            var filter = filterBuilder.Empty;

            if (!string.IsNullOrEmpty(searchParams.Email))
                filter &= filterBuilder.Regex(u => u.Email, new BsonRegularExpression(searchParams.Email, "i"));

            if (!string.IsNullOrEmpty(searchParams.PhoneNumber))
                filter &= filterBuilder.Eq(u => u.PhoneNumber, searchParams.PhoneNumber);

            if (searchParams.IsDeactivated.HasValue)
                filter &= filterBuilder.Eq(u => u.IsDeleted, searchParams.IsDeactivated.Value);
            else
                filter &= filterBuilder.Eq(u => u.IsDeleted, false);

            if (searchParams.CreatedFrom.HasValue)
                filter &= filterBuilder.Gte(u => u.CreatedAt, searchParams.CreatedFrom.Value);

            if (searchParams.CreatedTo.HasValue)
                filter &= filterBuilder.Lte(u => u.CreatedAt, searchParams.CreatedTo.Value);

            var query = _users.Find(filter);

            // Sorting
            if (!string.IsNullOrEmpty(searchParams.SortBy))
            {
                var sort = searchParams.IsDescending 
                    ? Builders<User>.Sort.Descending(searchParams.SortBy) 
                    : Builders<User>.Sort.Ascending(searchParams.SortBy);
                query = query.Sort(sort);
            }
            else
            {
                query = query.Sort(Builders<User>.Sort.Descending(u => u.CreatedAt));
            }

            var totalCount = await _users.CountDocumentsAsync(filter);
            var items = await query
                .Skip((searchParams.PageIndex - 1) * searchParams.PageSize)
                .Limit(searchParams.PageSize)
                .ToListAsync();

            return new PagedResult<User>
            {
                Items = items,
                TotalCount = (int)totalCount,
                PageIndex = searchParams.PageIndex,
                PageSize = searchParams.PageSize
            };
        }
    }
}
