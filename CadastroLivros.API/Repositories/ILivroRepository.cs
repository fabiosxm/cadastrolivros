using CadastroLivros.API.Models;
using CadastroLivros.API.Dtos;

namespace CadastroLivros.API.Repositories
{
    public interface ILivroRepository
    {
        IEnumerable<Livro> ObterTodos();
        Livro ObterPorId(int id);
        void Adicionar(Livro livro);
        void Atualizar(Livro livro);
        void Excluir(int id);
        IEnumerable<Autor> ListarDadosDaView();
    }
}