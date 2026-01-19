namespace CadastroLivros.API.Dtos
{
    public class RelatorioDto
    {
        public List<VwRelatorioAcervoDto> view { get; set; } = new();

        public List<AutorDto> getAutores()
        {
            var autores = new List<AutorDto>();

            foreach (var linha in view)
            {
                
            }

            return null;
        }
    }

    public class VwRelatorioAcervoDto
    {
        public string Autor_Codigo { get; set; } = string.Empty;
        public string Autor_Nome { get; set; } = string.Empty;
        public string Livro_Codigo { get; set; } = string.Empty;
        public string Livro_Titulo { get; set; } = string.Empty;
        public string Livro_Editora { get; set; } = string.Empty;
        public string Livro_Edicao { get; set; } = string.Empty;
        public string Livro_Ano { get; set; } = string.Empty;
        public string Assunto_Codigo { get; set; } = string.Empty;
        public string Assunto_Descricao { get; set; } = string.Empty;
        public string FormaCompra_Codigo { get; set; } = string.Empty;
        public string FormaCompra_Descricao { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
    }

    public class LivroDto
    {
        public string Livro_Codigo { get; set; } = string.Empty;
        public string Livro_Titulo { get; set; } = string.Empty;
        public string Livro_Editora { get; set; } = string.Empty;
        public string Livro_Edicao { get; set; } = string.Empty;
        public string Livro_Ano { get; set; } = string.Empty;
    }

    public class AssuntoDto
    {
        public int Assunto_Codigo { get; set; }
        public string Assunto_Descricao { get; set; } = string.Empty;
    }

    public class PrecoDto
    {
        public string FormaCompra_Codigo { get; set; } = string.Empty;
        public string FormaCompra_Descricao { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;

    }

    public class AutorDto
    {
        public int Autor_Codigo { get; set; }
        public string Autor_Nome { get; set; } = string.Empty;

        public List<LivroDto> Livros { get; set; } = new();
        public List<AssuntoDto> Assuntos { get; set; } = new();
        public List<PrecoDto> Precos { get; set; } = new();
    }
}