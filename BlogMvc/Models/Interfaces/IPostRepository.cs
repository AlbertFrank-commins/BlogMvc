using System.Collections.Generic;
using System.Threading.Tasks;
using BlogMvc.Models.Domain;

namespace BlogMvc.Models.Core
{
    public interface IPostRepository
    {
        Task<List<Post>> GetAllAsync();
        Task<Post?> GetByIdAsync(int id);
        Task AddAsync(Post post);
        Task UpdateAsync(Post post);
        Task DeleteAsync(int id);
        Task<List<Post>> GetPublishedAsync();
    }
}
