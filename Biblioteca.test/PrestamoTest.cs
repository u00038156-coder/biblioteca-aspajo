using Biblioteca.web.Services;

namespace Biblioteca.test
{
    public class PrestamoTest
    {
        [Fact]
        public void RegistrarPrestamo_LibroYUsuarioValidos_DescuentaStockYCreaPrestamoActivo()
        {
            var service = new BibliotecaService();
            var libro = service.RegistrarLibro("1984", "George Orwell", "978-0451524935", 1949, 2);
            var usuario = service.RegistrarUsuario("María López", "74445555", "maria@correo.com");

            var prestamo = service.RegistrarPrestamo(libro.Id, usuario.Id, 10);

            Assert.Equal(1, prestamo.Id);
            Assert.False(prestamo.Devuelto);
            Assert.Equal(1, service.ObtenerLibroPorId(libro.Id)!.StockDisponible);
            Assert.Single(service.ObtenerPrestamosActivos());
        }

        [Fact]
        public void RegistrarPrestamo_SinStockDisponible_LanzaInvalidOperationException()
        {
            var service = new BibliotecaService();
            var libro = service.RegistrarLibro("Dune", "Frank Herbert", "978-0441172719", 1965, 1);
            var usuario1 = service.RegistrarUsuario("Pedro Ruiz", "75556666", "pedro@correo.com");
            var usuario2 = service.RegistrarUsuario("Sofía Díaz", "76667777", "sofia@correo.com");

            service.RegistrarPrestamo(libro.Id, usuario1.Id);

            Assert.Throws<InvalidOperationException>(() =>
                service.RegistrarPrestamo(libro.Id, usuario2.Id));
        }

        [Fact]
        public void RegistrarPrestamo_UsuarioInactivo_LanzaInvalidOperationException()
        {
            var service = new BibliotecaService();
            var libro = service.RegistrarLibro("Fundación", "Isaac Asimov", "978-0553293357", 1951, 3);
            var usuario = service.RegistrarUsuario("Jorge Paz", "77778888", "jorge@correo.com");
            service.DesactivarUsuario(usuario.Id);

            Assert.Throws<InvalidOperationException>(() =>
                service.RegistrarPrestamo(libro.Id, usuario.Id));
        }

        [Fact]
        public void RegistrarDevolucion_PrestamoActivo_RestauraStockYMarcaDevuelto()
        {
            var service = new BibliotecaService();
            var libro = service.RegistrarLibro("Fahrenheit 451", "Ray Bradbury", "978-1451673319", 1953, 1);
            var usuario = service.RegistrarUsuario("Elena Vega", "78889999", "elena@correo.com");
            var prestamo = service.RegistrarPrestamo(libro.Id, usuario.Id);

            var devuelto = service.RegistrarDevolucion(prestamo.Id);

            Assert.True(devuelto.Devuelto);
            Assert.Equal(1, service.ObtenerLibroPorId(libro.Id)!.StockDisponible);
            Assert.Empty(service.ObtenerPrestamosActivos());
        }
    }
}