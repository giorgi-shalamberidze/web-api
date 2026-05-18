using WorkProject.Models;

namespace WorkProject.Interfaces
{
    public interface IAuthService
    {
        Task<User?> LoginAsync(string username, string password);
    }
}
