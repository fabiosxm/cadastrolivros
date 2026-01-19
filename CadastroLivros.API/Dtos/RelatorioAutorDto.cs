namespace CadastroLivros.API.Dtos
{
    public class RelatorioAutorDto
    {
        public string NomeAutor { get; set; } = string.Empty;
        public List<RelatorioLivroDto> Livros { get; set; } = new();
    }

    public class RelatorioLivroDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string Editora { get; set; } = string.Empty;
        public string Ano { get; set; } = string.Empty;
        public string Assuntos { get; set; } = string.Empty;
        public List<RelatorioPrecoDto> Precos { get; set; } = new();
    }

    public class RelatorioPrecoDto
    {
        public string FormaCompra { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }
}