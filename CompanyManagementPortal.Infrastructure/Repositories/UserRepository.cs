using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementPortal.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IAppDbContext _context;

        public UserRepository(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AppUser>> GetAllAsync() =>
            await _context.Users.ToListAsync();

        public async Task<AppUser> GetByIdAsync(int id) =>
            await _context.Users.FindAsync(id);

        public async Task<AppUser> GetByUsernameAsync(string username) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        public async Task AddAsync(AppUser user) =>
            await _context.Users.AddAsync(user);

        public void Remove(AppUser user) =>
            _context.Users.Remove(user);
    }
}
