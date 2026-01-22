using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace YapaFoodsF.Models
{
    public class Oferta
    {
        [Key]
        public int OfertaID { get; set; }
        [Required]
        public string Titulo { get; set; } = null!; // Ejemplo: "Pack Sorpresa" [cite: 39]
        public string? Descripcion { get; set; }
 
        public int CantidadDisponible { get; set; }
        public DateTime FechaExpiracion { get; set; }
        public int LocalID { get; set; }
        public Local? Local { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioDescuento { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioOriginal { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioYapa { get; set; }
        public int Cantidad { get; set; }
        public string? ImagenUrl { get; set; }
    }
}