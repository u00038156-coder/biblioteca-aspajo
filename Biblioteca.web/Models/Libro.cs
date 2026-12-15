namespace Biblioteca.web.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int AnioPublicacion { get; set; }
        public int StockDisponible { get; set; }
        public bool Disponible => StockDisponible > 0;
    }
}
