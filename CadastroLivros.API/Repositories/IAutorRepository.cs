using CadastroLivros.API.Models;

namespace CadastroLivros.API.Repositories
{
    public interface IAutorRepository
    {
        IEnumerable<Autor> ObterTodos();
        Autor ObterPorId(int id);
        void Adicionar(Autor autor);
        void Atualizar(Autor autor);
        void Excluir(int id);
    }
}