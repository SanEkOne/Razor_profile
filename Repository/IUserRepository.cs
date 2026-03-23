using WebApplication1.Model;

namespace WebApplication1.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetUserAsync(int id);
    }
}
