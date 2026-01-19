using CadastroLivros.API.Models;

namespace CadastroLivros.API.Repositories
{
    public interface IFormaCompraRepository
    {
        IEnumerable<FormaCompra> ObterTodos();
        FormaCompra ObterPorId(int id);
        void Adicionar(FormaCompra formaCompra);
        void Atualizar(FormaCompra formaCompra);
        void Excluir(int id);
    }
}