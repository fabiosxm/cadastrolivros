using CadastroLivros.API.Models;

public interface IRelatorioService
{
    byte[] GerarRelatorioPdf(List<Autor> autores);
}