using System;
using System.ComponentModel.DataAnnotations;

namespace EL_SABOR_DE_CASA_API.Models
{
    public class IngredienteCantidad
    {
        public int Id { get; set; }

        [Range(0, 99999)]
        public decimal Cantidad { get; set; }

        [MaxLength(255)]
        public string NotaPreparacion { get; set; }

        public bool Opcional { get; set; }

        [Range(1, 100)]
        public int OrdenVisual { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relaciones
        public int RecetaId { get; set; }
        public Receta Receta { get; set; }

        public int IngredienteId { get; set; }
        public Ingrediente Ingrediente { get; set; }
    }
}
