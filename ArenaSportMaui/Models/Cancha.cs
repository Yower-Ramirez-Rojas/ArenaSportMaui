using SQLite;

namespace ArenaSportMaui.Models
{
    public class Cancha
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NombreCancha { get; set; } = string.Empty;
        public string Superficie { get; set; } = string.Empty; 
        public double ValorHora { get; set; }
    }
}