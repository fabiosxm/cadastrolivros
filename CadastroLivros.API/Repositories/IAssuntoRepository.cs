using CadastroLivros.API.Models;

namespace CadastroLivros.API.Repositories
{
    public interface IAssuntoRepository
    {
        IEnumerable<Assunto> ObterTodos();
        Assunto ObterPorId(int id);
        void Adicionar(Assunto assunto);
        void Atualizar(Assunto assunto);
        void Excluir(int id);
    }
}