using System.Collections.Generic;
using System.Threading.Tasks;
using BlogMvc.Models.Domain;

namespace BlogMvc.Models.Core
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public Task<List<Post>> ListarPublicadosAsync()
        {
            // Aquí podrías añadir reglas de negocio, por ahora
            // solo delegamos al repositorio.
            return _postRepository.GetPublishedAsync();
        }

        public Task<Post?> ObtenerPorIdAsync(int id)
        {
            return _postRepository.GetByIdAsync(id);
        }

        public async Task CrearAsync(Post post)
        {
            // Si quieres, puedes meter reglas: validar longitud, etc.
            await _postRepository.AddAsync(post);
        }

        public async Task ActualizarAsync(Post post)
        {
            post.FechaActualizacion = System.DateTime.UtcNow;
            await _postRepository.UpdateAsync(post);
        }

        public Task EliminarAsync(int id)
        {
            return _postRepository.DeleteAsync(id);
        }
    }
}
