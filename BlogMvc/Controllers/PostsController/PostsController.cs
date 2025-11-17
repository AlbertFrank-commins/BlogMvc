using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BlogMvc.Models.Core;
using BlogMvc.Models.Domain;

namespace BlogMvc.Controllers
{
    public class PostsController : Controller
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        // GET: /Posts
        public async Task<IActionResult> Index()
        {
            var posts = await _postService.ListarPublicadosAsync();
            return View(posts);
        }

        // GET: /Posts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var post = await _postService.ObtenerPorIdAsync(id);
            if (post == null)
                return NotFound();

            return View(post);
        }

        // GET: /Posts/Create
        public IActionResult Create()
        {
            return View(new Post());
        }

        // POST: /Posts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Post post)
        {
            if (!ModelState.IsValid)
                return View(post);

            await _postService.CrearAsync(post);
            TempData["Success"] = "El post se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Posts/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var post = await _postService.ObtenerPorIdAsync(id);
            if (post == null)
                return NotFound();

            return View(post);
        }

        // POST: /Posts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Post post)
        {
            if (id != post.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(post);

            await _postService.ActualizarAsync(post);
            TempData["Success"] = "El post se actualizó correctamente.";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _postService.EliminarAsync(id);
            TempData["Success"] = "El post se eliminó correctamente.";
            return RedirectToAction(nameof(Index));
        }


       
    }
}
