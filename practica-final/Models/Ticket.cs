using System.ComponentModel.DataAnnotations;

namespace practica_final.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Debe seleccionar un afiliado.")]
        public  int AfiliadoId { get; set; }
        [Required(ErrorMessage = "Debe ingresar la fecha de solicitud.")]
        [DataType(DataType.Date)]
        public DateTime FechaSolicitud { get; set; }
        public string? Observacion { get; set; }
        public Afiliado? afiliado { get; set; }
        public ICollection<TicketDetalle> Detalles { get; set; } = new List<TicketDetalle>();
    }
}
