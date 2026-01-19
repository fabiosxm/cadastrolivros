namespace CadastroLivros.API.Models
{
    public class LivroPreco
    {
        public int Livro_Codl { get; set; }
        public int FormaCompra_CodFc { get; set; }
        public decimal Preco { get; set; }
        
        public FormaCompra FormaCompra{ get; set; } = new();
    }
}