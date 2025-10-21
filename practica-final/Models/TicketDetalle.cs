namespace practica_final.Models
{
    public class TicketDetalle
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string? DescripcionPedido { get; set; }
        public int EstadoId { get; set; }
        public DateOnly fechaEstado { get; set; }
        public Ticket? ticket { get; set; }
        public Estado? estado { get; set; }
    }
}
