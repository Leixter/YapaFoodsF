namespace YapaFoods.Web.Models
{
    public class Reserva
    {
        public int ReservaID { get; set; }
        public int OfertaID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime FechaReserva { get; set; }

        // Debe llamarse igual que en SQL: EstadoReserva
        public string EstadoReserva { get; set; } = "Pendiente";

        // Agregamos la referencia a Oferta para ver el título
        public YapaFoodsF.Models.Oferta? Oferta { get; set; }
    }
}