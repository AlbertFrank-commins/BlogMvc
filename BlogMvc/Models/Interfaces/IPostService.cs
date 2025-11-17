using System.Collections.Generic;
using System.Threading.Tasks;
using BlogMvc.Models.Domain;

namespace BlogMvc.Models.Core
{
    public interface IPostService
    {
        Task<List<Post>> ListarPublicadosAsync();
        Task<Post?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Post post);
        Task ActualizarAsync(Post post);
        Task EliminarAsync(int id);
    }
}
