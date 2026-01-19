namespace CadastroLivros.API.Models
{
    public class Autor
    {
        public int CodAu { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<Livro> Livros { get; set; } = new();

        public void addLivro(Livro? livro)
        {
            if (livro != null && Livros.Find(l => l.Codl == livro.Codl) == null)
                Livros.Add(livro);
        }
    }
}