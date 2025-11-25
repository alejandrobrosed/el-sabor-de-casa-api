using System;
using System.ComponentModel.DataAnnotations;

namespace EL_SABOR_DE_CASA_API.Models
{
    public class NotaUsuarioReceta
    {
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Titulo { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Contenido { get; set; }

        public bool Favorita { get; set; }

        [Range(0, 5)]
        public int Puntuacion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relación con Receta
        public int RecetaId { get; set; }
        public Receta Receta { get; set; }
    }
}
