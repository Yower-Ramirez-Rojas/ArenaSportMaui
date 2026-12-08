using SQLite;

namespace ArenaSportMaui.Models
{
    public class ClienteSocio
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public bool EsSocioFrecuente { get; set; }
    }
}