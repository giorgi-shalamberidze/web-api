using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkProject.Data;
using WorkProject.Interfaces;
using WorkProject.Models;

namespace WorkProject.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;
        private static int _nextid = 1;

        public BlogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BlogPost>> GetAllAsync()
        {
            return await _context.BlogPosts.ToListAsync();
        }

        public async Task<BlogPost?> GetByIdAsync(int id)
        {
            return await _context.BlogPosts.FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task AddAsync(BlogPost post)
        {
            post.PublishedDateTime = DateTime.Now;
            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BlogPost post)
        {
            _context.BlogPosts.Update(post);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BlogPost>> SearchAsync([FromQuery] string title)
        {
            return await _context.BlogPosts.
                Where(n => n.Title.Contains(title)).
                ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var postToDelete = await _context.BlogPosts.FirstOrDefaultAsync(n => n.Id == id);
            if(postToDelete != null)
            {
                _context.BlogPosts.Remove(postToDelete);
                await _context.SaveChangesAsync();
            }

        }
    }
}
