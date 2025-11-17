using BlogMvc.Models.Domain;
using Microsoft.EntityFrameworkCore;


namespace BlogMvc.Models.Infrastructure
{
    public class BlogDbContext : DbContext
    {
        public BlogDbContext(DbContextOptions<BlogDbContext> options)
            : base(options)
        {
        }

        public DbSet<Post> Posts { get; set; }
    }
}
