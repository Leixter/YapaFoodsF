using System;
using System.ComponentModel.DataAnnotations;

namespace YapaFoodsF.Models
{
    public class Reserva
    {
        [Key]
        public int ReservaID { get; set; }
        public int OfertaID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime FechaReserva { get; set; }

        // CAMBIO IMPORTANTE: Debe llamarse igual que en SQL
        public string EstadoReserva { get; set; } = "Pendiente";

        public Oferta? Oferta { get; set; }
    }
}