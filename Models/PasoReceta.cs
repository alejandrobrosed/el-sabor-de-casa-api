using System;
using System.ComponentModel.DataAnnotations;

namespace EL_SABOR_DE_CASA_API.Models
{
    public class PasoReceta
    {
        //Lo genera automaticamente la bd, diferencia un paso de otro
        public int Id { get; set; }
        //Indica en que lugar va este paso dentro de la receta
        [Range(1, 100)]
        public int Orden { get; set; }
        //Texto que explica que hacer en este paso
        [Required]
        [MaxLength(1000)]
        public string Instrucciones { get; set; }
        //Tiempo en minutos , de cuanto tardas en hacer ese paso
        [Range(0, 300)]
        public int TiempoEstimadoMin { get; set; }
        //Indica si este paso es opcional o no
        public bool Opcional { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relación con Receta
        public int RecetaId { get; set; }
        public Receta Receta { get; set; }
    }
}
