using Biblioteca.web.Models;

namespace Biblioteca.web.Services
{
    public class BibliotecaService
    {
        private readonly List<Libro> _libros = new();
        private readonly List<Usuario> _usuarios = new();
        private readonly List<Prestamo> _prestamos = new();
        private int _nextLibroId = 1;

        public Libro RegistrarLibro(string titulo, string autor, string isbn, int anioPublicacion, int stockInicial)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título del libro es obligatorio.", nameof(titulo));

            if (string.IsNullOrWhiteSpace(autor))
                throw new ArgumentException("El autor del libro es obligatorio.", nameof(autor));

            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("El ISBN es obligatorio.", nameof(isbn));

            if (stockInicial < 0)
                throw new ArgumentException("El stock inicial no puede ser negativo.", nameof(stockInicial));

            if (_libros.Any(l => l.ISBN.Equals(isbn.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Ya existe un libro registrado con el ISBN {isbn}.");

            var libro = new Libro
            {
                Id = _nextLibroId++,
                Titulo = titulo.Trim(),
                Autor = autor.Trim(),
                ISBN = isbn.Trim(),
                AnioPublicacion = anioPublicacion,
                StockDisponible = stockInicial
            };

            _libros.Add(libro);
            return libro;
        }

        public IReadOnlyList<Libro> ObtenerTodosLosLibros() => _libros.AsReadOnly();

        public IReadOnlyList<Libro> BuscarLibros(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
                return ObtenerTodosLosLibros();

            var termino = criterio.Trim();
            return _libros
                .Where(l => l.Titulo.Contains(termino, StringComparison.OrdinalIgnoreCase)
                         || l.Autor.Contains(termino, StringComparison.OrdinalIgnoreCase)
                         || l.ISBN.Contains(termino, StringComparison.OrdinalIgnoreCase))
                .ToList()
                .AsReadOnly();
        }

        public Libro? ObtenerLibroPorId(int id) => _libros.FirstOrDefault(l => l.Id == id);
    }
}