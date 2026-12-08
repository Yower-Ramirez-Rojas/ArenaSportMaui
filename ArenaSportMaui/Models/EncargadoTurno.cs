using SQLite;

namespace ArenaSportMaui.Models
{
    public class EncargadoTurno
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;
        public string Turno { get; set; } = string.Empty; 
        public string Telefono { get; set; } = string.Empty;
    }
}