using SQLite;

namespace ArenaSportMaui.Models
{
    public class ReservaCancha
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        
        public int CanchaId { get; set; }
        public int ClienteSocioId { get; set; }
        public int EncargadoTurnoId { get; set; }

        
        public DateTime FechaReserva { get; set; } = DateTime.Today;
        public int Horas { get; set; } = 1;
        public double TotalPagar { get; set; }
        public bool IncluyeBalon { get; set; } 
        public string Estado { get; set; } = "Pendiente"; 

       
        [Ignore]
        public string NombreCanchaTexto { get; set; } = string.Empty;

        [Ignore]
        public string NombreClienteTexto { get; set; } = string.Empty;

        [Ignore]
        public string NombreEncargadoTexto { get; set; } = string.Empty;
    }
}