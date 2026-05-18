using WorkProject.Models;

namespace WorkProject.Interfaces
{
    public interface IBlogService
    {
        Task<List<BlogPost>> GetAllAsync();
        Task<BlogPost?> GetByIdAsync(int Id);
        Task AddAsync(BlogPost post);
        Task UpdateAsync(BlogPost post);
        Task DeleteAsync(int Id);
        Task<List<BlogPost>> SearchAsync(string title);
    }
}
