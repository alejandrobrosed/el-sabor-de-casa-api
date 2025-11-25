using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EL_SABOR_DE_CASA_API.Models
{
    public class Categoria
    {

        //Indicador unico de categoria, lo general la bd
        public int Id { get; set; }
        //Nombre de la categoria
        [Required]
        [MaxLength(60)]
        public string Nombre { get; set; }
        //Texto corto que describe la categoria
        [MaxLength(255)]
        public string Descripcion { get; set; }
        //Permite activar o desactivar la categoria
        public bool Activa { get; set; } = true;
        //Numero que muestra en que orden se mostraran las categorias
        [Range(1, 100)]
        public int OrdenVisual { get; set; }
        //Fecha de creacion de la categoria
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }

        public ICollection<Receta> Recetas { get; set; }
    }
}
