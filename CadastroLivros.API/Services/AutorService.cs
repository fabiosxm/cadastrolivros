using CadastroLivros.API.Models;
using CadastroLivros.API.Repositories;

namespace CadastroLivros.API.Services
{
    public class AutorService
    {
        private readonly IAutorRepository _repository;

        public AutorService(IAutorRepository repository)
        {
            _repository = repository;
        }

        public void Adicionar(Autor autor)
        {
            if (string.IsNullOrWhiteSpace(autor.Nome))
                throw new ArgumentException("O nome do autor é obrigatório.");

            _repository.Adicionar(autor);
        }
    }
}