using CMR_API.Models;
using CMR_API.Interfaces;
using MongoDB.Driver;
using CMR_API.DBContext;

namespace CMR_API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MongoDbContext _context;
        public UserRepository(MongoDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<User>> GetAllAsync() => await _context.Users.Find(_ => true).ToListAsync();
        public async Task<User> GetByIdAsync(string id) => await _context.Users.Find(u => u.Id == id).FirstOrDefaultAsync();
        public async Task<User> CreateAsync(User user)
        {
            await _context.Users.InsertOneAsync(user);
            return user;
        }
        public async Task UpdateAsync(string id, User user) => await _context.Users.ReplaceOneAsync(u => u.Id == id, user);
        public async Task DeleteAsync(string id) => await _context.Users.DeleteOneAsync(u => u.Id == id);
    }
}

