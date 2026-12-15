using Biblioteca.web.Services;

namespace Biblioteca.test
{
    public class LibroTests
    {
        [Fact]
        public void RegistrarLibro_DatosValidos_AsignaIdYGuardaEnCatalogo()
        {
            var service = new BibliotecaService();

            var libro = service.RegistrarLibro("Cien años de soledad", "Gabriel García Márquez", "978-0307474728", 1967, 5);

            Assert.Equal(1, libro.Id);
            Assert.True(libro.Disponible);
            Assert.Single(service.ObtenerTodosLosLibros());
        }

        [Fact]
        public void RegistrarLibro_IsbnDuplicado_LanzaInvalidOperationException()
        {
            var service = new BibliotecaService();
            service.RegistrarLibro("El Principito", "Antoine de Saint-Exupéry", "978-0156012195", 1943, 3);

            Assert.Throws<InvalidOperationException>(() =>
                service.RegistrarLibro("Otro título", "Otro autor", "978-0156012195", 2000, 1));
        }

        [Fact]
        public void BuscarLibros_PorTituloOAutor_RetornaCoincidencias()
        {
            var service = new BibliotecaService();
            service.RegistrarLibro("Clean Code", "Robert C. Martin", "978-0132350884", 2008, 4);
            service.RegistrarLibro("The Pragmatic Programmer", "Andrew Hunt", "978-0135957059", 2019, 2);

            var resultados = service.BuscarLibros("Clean");

            Assert.Single(resultados);
            Assert.Equal("Clean Code", resultados[0].Titulo);
        }
    }
}
