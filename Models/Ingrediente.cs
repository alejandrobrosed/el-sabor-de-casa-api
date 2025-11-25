using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EL_SABOR_DE_CASA_API.Models
{
    public class Ingrediente
    {
        //Identificador único del ingrediente.
        public int Id { get; set; }
        //Nombre del ingrediente
        [Required]
        [MaxLength(80)]
        public string Nombre { get; set; }
        //Descripcion del ingrediente
        [MaxLength(255)]
        public string Descripcion { get; set; }
        //indica la medida del ingrediente ya sea en g, ml, unidad, cucharada...
        [Required]
        [MaxLength(20)]
        public string UnidadBase { get; set; }
        //Calorias del ingrediente
        [Range(0, 10000)]
        public decimal CaloriasPorUnidad { get; set; }
        //Indica si es seguro para celiacos
        public bool AptoCeliacos { get; set; }

        public DateTime FechaAlta { get; set; } = DateTime.UtcNow;

        public ICollection<IngredienteCantidad> RecetasConEsteIngrediente { get; set; }
    }
}
