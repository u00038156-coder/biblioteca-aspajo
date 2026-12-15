using Biblioteca.web.Services;

namespace Biblioteca.test
{
    public class UsuarioTest
    {
        [Fact]
        public void RegistrarUsuario_DatosValidos_AsignaIdYMarcaActivo()
        {
            var service = new BibliotecaService();

            var usuario = service.RegistrarUsuario("Ana Torres", "71234567", "ana.torres@correo.com");

            Assert.Equal(1, usuario.Id);
            Assert.True(usuario.Activo);
            Assert.Single(service.ObtenerTodosLosUsuarios());
        }

        [Fact]
        public void RegistrarUsuario_DocumentoDuplicado_LanzaInvalidOperationException()
        {
            var service = new BibliotecaService();
            service.RegistrarUsuario("Carlos Pérez", "70001111", "carlos@correo.com");

            Assert.Throws<InvalidOperationException>(() =>
                service.RegistrarUsuario("Otro Nombre", "70001111", "otro@correo.com"));
        }

        [Fact]
        public void DesactivarUsuario_UsuarioExistente_CambiaEstadoAInactivo()
        {
            var service = new BibliotecaService();
            var usuario = service.RegistrarUsuario("Luis Gómez", "72223333", "luis@correo.com");

            var resultado = service.DesactivarUsuario(usuario.Id);

            Assert.True(resultado);
            Assert.False(service.ObtenerUsuarioPorId(usuario.Id)!.Activo);
        }
    }
}
