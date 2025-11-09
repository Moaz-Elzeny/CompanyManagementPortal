using CompanyManagementPortal.Domain;

namespace CompanyManagementPortal.Interfaces
{
    public interface IUserRepository : IRepository<AppUser>
    {
        Task<AppUser> GetByUsernameAsync(string username);
    }
}
