using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EL_SABOR_DE_CASA_API.Models
{
    public class Receta
    {
        //Es la clave primaria de la receta, lo genera automaticamente la bd y identifica una receta unica
        public int Id { get; set; }
        [Required]
        [MaxLength(120)]
        //Nombre de la receta
        public string Nombre { get; set; }

        [Required]
        [MaxLength(1000)]
        //Descripcion de la receta
        public string Descripcion { get; set; }

        //Tiempo de preparcion de la receta en minutos
        [Range(1, 1000)]
        public int TiempoPreparacionMin { get; set; }
        //Velocidad media de la receta
        [Range(0, 5)]
        public decimal ValoracionMedia { get; set; }
        //Indica si la receta es vegana o no
        public bool Vegana { get; set; }
        //Fecha en que la receta fue creada.
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relacion con categoria
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public ICollection<PasoReceta> Pasos { get; set; }
        public ICollection<IngredienteCantidad> Ingredientes { get; set; }
        public ICollection<NotaUsuarioReceta> NotasUsuarios { get; set; }
    }
}
