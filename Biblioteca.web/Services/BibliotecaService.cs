using Biblioteca.web.Models;

namespace Biblioteca.web.Services
{
    public class BibliotecaService
    {
        private readonly List<Libro> _libros = new();
        private readonly List<Usuario> _usuarios = new();
        private readonly List<Prestamo> _prestamos = new();
        private int _nextLibroId = 1;
        private int _nextUsuarioId = 1;
        private int _nextPrestamoId = 1;

        // --- GESTIÓN DE LIBROS ---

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

        // --- GESTIÓN DE USUARIOS ---

        public Usuario RegistrarUsuario(string nombreCompleto, string documentoIdentidad, string correo)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                throw new ArgumentException("El nombre completo es obligatorio.", nameof(nombreCompleto));

            if (string.IsNullOrWhiteSpace(documentoIdentidad))
                throw new ArgumentException("El documento de identidad es obligatorio.", nameof(documentoIdentidad));

            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@'))
                throw new ArgumentException("Debe ingresar un correo electrónico válido.", nameof(correo));

            if (_usuarios.Any(u => u.DocumentoIdentidad.Equals(documentoIdentidad.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Ya existe un usuario con el documento {documentoIdentidad}.");

            var usuario = new Usuario
            {
                Id = _nextUsuarioId++,
                NombreCompleto = nombreCompleto.Trim(),
                DocumentoIdentidad = documentoIdentidad.Trim(),
                Correo = correo.Trim(),
                Activo = true
            };

            _usuarios.Add(usuario);
            return usuario;
        }

        public IReadOnlyList<Usuario> ObtenerTodosLosUsuarios() => _usuarios.AsReadOnly();

        public Usuario? ObtenerUsuarioPorId(int id) => _usuarios.FirstOrDefault(u => u.Id == id);

        public bool DesactivarUsuario(int id)
        {
            var usuario = ObtenerUsuarioPorId(id);
            if (usuario is null)
                return false;

            usuario.Activo = false;
            return true;
        }

        // --- GESTIÓN DE PRÉSTAMOS Y DEVOLUCIONES ---

        public Prestamo RegistrarPrestamo(int libroId, int usuarioId, int diasPrestamo = 7)
        {
            if (diasPrestamo <= 0)
                throw new ArgumentException("Los días de préstamo deben ser mayores a cero.", nameof(diasPrestamo));

            var libro = ObtenerLibroPorId(libroId)
                ?? throw new InvalidOperationException("El libro especificado no existe.");

            var usuario = ObtenerUsuarioPorId(usuarioId)
                ?? throw new InvalidOperationException("El usuario especificado no existe.");

            if (!usuario.Activo)
                throw new InvalidOperationException("El usuario se encuentra inactivo y no puede solicitar préstamos.");

            if (!libro.Disponible)
                throw new InvalidOperationException("No hay ejemplares disponibles de este libro para prestar.");

            libro.StockDisponible--;

            var ahora = DateTime.UtcNow;
            var prestamo = new Prestamo
            {
                Id = _nextPrestamoId++,
                LibroId = libro.Id,
                UsuarioId = usuario.Id,
                FechaPrestamo = ahora,
                FechaDevolucionEsperada = ahora.AddDays(diasPrestamo)
            };

            _prestamos.Add(prestamo);
            return prestamo;
        }

        public Prestamo RegistrarDevolucion(int prestamoId)
        {
            var prestamo = _prestamos.FirstOrDefault(p => p.Id == prestamoId)
                ?? throw new InvalidOperationException("El préstamo especificado no existe.");

            if (prestamo.Devuelto)
                throw new InvalidOperationException("Este préstamo ya fue devuelto anteriormente.");

            var libro = ObtenerLibroPorId(prestamo.LibroId)
                ?? throw new InvalidOperationException("No se encontró el libro asociado al préstamo.");

            prestamo.FechaDevolucionReal = DateTime.UtcNow;
            libro.StockDisponible++;

            return prestamo;
        }

        public IReadOnlyList<Prestamo> ObtenerPrestamosActivos() =>
            _prestamos.Where(p => !p.Devuelto).ToList().AsReadOnly();

        public IReadOnlyList<Prestamo> ObtenerTodosLosPrestamos() => _prestamos.AsReadOnly();
    }
}