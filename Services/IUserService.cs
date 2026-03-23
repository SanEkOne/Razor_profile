using WebApplication1.Model;

namespace WebApplication1.Services
{
    public interface IUserService
    {
        public Task<User?> GetUser(int id);
    }
}
