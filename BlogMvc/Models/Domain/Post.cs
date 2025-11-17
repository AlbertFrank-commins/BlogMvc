using System;
using System.ComponentModel.DataAnnotations;

namespace BlogMvc.Models.Domain
{
    public class Post
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Contenido { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaActualizacion { get; set; }

        public bool Publicado { get; set; } = true;
    }
}
