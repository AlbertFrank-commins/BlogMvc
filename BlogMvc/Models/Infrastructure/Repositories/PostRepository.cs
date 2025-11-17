using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogMvc.Models.Core;
using BlogMvc.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace BlogMvc.Models.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly BlogDbContext _context;

        public PostRepository(BlogDbContext context)
        {
            _context = context;
        }

        public async Task<List<Post>> GetAllAsync()
        {
            return await _context.Posts
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Post?> GetByIdAsync(int id)
        {
            return await _context.Posts.FindAsync(id);
        }

        public async Task AddAsync(Post post)
        {
            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Post post)
        {
            _context.Posts.Update(post);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var post = await GetByIdAsync(id);
            if (post != null)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Post>> GetPublishedAsync()
        {
            return await _context.Posts
                .Where(p => p.Publicado)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }
    }
}
