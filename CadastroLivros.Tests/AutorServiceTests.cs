using Moq;
using CadastroLivros.API.Models;
using CadastroLivros.API.Repositories;
using CadastroLivros.API.Services;

namespace SistemaBiblioteca.Tests
{
    public class AutorServiceTests
    {
        [Fact]
        public void AdicionarAutor_DeveRetornarErro_QuandoNomeForVazio()
        {
            var repoMock = new Mock<IAutorRepository>();
            var service = new AutorService(repoMock.Object);
            var autorInvalido = new Autor { Nome = "" };

            var ex = Assert.Throws<ArgumentException>(() => service.Adicionar(autorInvalido));
            Assert.Equal("O nome do autor é obrigatório.", ex.Message);
        }

        [Fact]
        public void AdicionarAutor_DeveChamarRepositorio_QuandoAutorForValido()
        {
            var repoMock = new Mock<IAutorRepository>();
            var service = new AutorService(repoMock.Object);
            var autorValido = new Autor { Nome = "Machado de Assis" };

            service.Adicionar(autorValido);

            repoMock.Verify(r => r.Adicionar(It.IsAny<Autor>()), Times.Once);
        }
    }
}