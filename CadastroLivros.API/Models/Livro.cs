namespace CadastroLivros.API.Models
{
    public class Livro
    {
        public int Codl { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Editora { get; set; } = string.Empty;
        public int Edicao { get; set; }
        public string AnoPublicacao { get; set; } = string.Empty;

        public List<Autor> Autores { get; set; } = new List<Autor>();
        public List<Assunto> Assuntos { get; set; } = new List<Assunto>();
        public List<LivroPreco> Precos { get; set; } = new List<LivroPreco>();

        public List<int> AutoresIds { get; set; } = new();
        public List<int> AssuntosIds { get; set; } = new();
        public List<int> PrecosIds { get; set; } = new();
    
        public void addAutor(Autor? autor)
        {
            if (autor != null && Autores.Find(a => a.CodAu == autor.CodAu) == null)
                Autores.Add(autor);
        }

        public void addAssunto(Assunto? assunto)
        {
            if (assunto != null && Assuntos.Find(a => a.CodAs == assunto.CodAs) == null)
                Assuntos.Add(assunto);
        }

        public void addPreco(LivroPreco? livroPreco)
        {
            if (livroPreco != null && Precos.Find(a => a.FormaCompra_CodFc == livroPreco.FormaCompra_CodFc) == null)
                Precos.Add(livroPreco);
        }
    }
}