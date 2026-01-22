using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YapaFoodsF.Models
{
    public class Local
    {
        [Key]
        public int LocalID { get; set; }

        [Required]
        public string Nombre { get; set; } = null!;

        public string Direccion { get; set; } = null!; // Verifica que no diga 'Direccion_Local'
        public string Telefono { get; set; } = null!;

        // Coordenadas para el Módulo 3 (Geolocalización)
        [Column(TypeName = "decimal(18,6)")]
        public decimal Latitud { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal Longitud { get; set; }

        public string? HorarioAtencion { get; set; }
    }

}
