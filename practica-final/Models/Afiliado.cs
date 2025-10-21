namespace practica_final.Models
{
    public class Afiliado
    {
        public int Id { get; set;  }
        public string? Apellido { get; set; }
        public string? Nombre { get; set; }
        public int DNI { get; set; }
        public DateTime fechaNacimiento { get; set; }
        public string? Foto { get; set; }
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
