using Microsoft.Data.SqlClient;
using CadastroLivros.API.Models;
using CadastroLivros.API.Dtos;

namespace CadastroLivros.API.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly string _connectionString = string.Empty;

        public LivroRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' não encontrada.");
        }

        public IEnumerable<Livro> ObterTodos()
        {
            var lista = new List<Livro>();
            var autores = new List<Autor>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT Codl, Titulo, Editora, Edicao, AnoPublicacao, las.Assunto_CodAs, ass.Descricao as AssuntoDescricao, lau.Autor_CodAu, aut.Nome as AutorNome,
                            lpr.FormaCompra_CodFc, lpr.Valor, fco.Descricao as FormaCompraDescricao
                            FROM Livro l 
                            left join Livro_Assunto las on l.Codl = las.Livro_Codl
                            left join Assunto ass on las.Assunto_codAs = ass.codAs
                            left join Livro_Autor lau on l.Codl = lau.Livro_Codl
                            left join Autor aut on lau.Autor_CodAu = aut.CodAu
                            left join Livro_Preco lpr on l.Codl  = lpr.Livro_Codl
                            left join Forma_Compra fco on lpr.FormaCompra_CodFc = fco.CodFc
                            ORDER BY Codl, Assunto_codAs, Autor_CodAu, FormaCompra_CodFc";
                var cmd = new SqlCommand(sql, conn);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Livro? livro = criarOuObterLivro(reader, lista);
                        
                        criarOuObterAutor(reader, livro, autores);
                        criarAssuntoLivro(reader, livro);
                        criarPrecoLivro(reader, livro);
                    }
                }
            }
            return lista;
        }

        public Livro ObterPorId(int id)
        {
            var lista = new List<Livro>();
            var autores = new List<Autor>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = @"SELECT Codl, Titulo, Editora, Edicao, AnoPublicacao, las.Assunto_CodAs, ass.Descricao as AssuntoDescricao, lau.Autor_CodAu, aut.Nome as AutorNome,
                            lpr.FormaCompra_CodFc, lpr.Valor, fco.Descricao as FormaCompraDescricao
                            FROM Livro l 
                            left join Livro_Assunto las on l.Codl = las.Livro_Codl
                            left join Assunto ass on las.Assunto_codAs = ass.codAs
                            left join Livro_Autor lau on l.Codl = lau.Livro_Codl
                            left join Autor aut on lau.Autor_CodAu = aut.CodAu
                            left join Livro_Preco lpr on l.Codl  = lpr.Livro_Codl
                            left join Forma_Compra fco on lpr.FormaCompra_CodFc = fco.CodFc
                            WHERE l.Codl = @id
                            ORDER BY Codl, Assunto_codAs, Autor_CodAu, FormaCompra_CodFc";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    Livro? livro = null;

                    while (reader.Read())
                    {
                        livro = criarOuObterLivro(reader, lista);
                        
                        criarOuObterAutor(reader, livro, autores);
                        criarAssuntoLivro(reader, livro);
                        criarPrecoLivro(reader, livro);
                    }
                    
                    return livro;
                }
            }
        }

        private Livro? criarOuObterLivro(SqlDataReader reader, List<Livro> livros)
        {
            var codl = (int?)(reader["Codl"] == DBNull.Value ? null : Convert.ToInt32(reader["Codl"]));
            Livro? livro = null;

            if (codl != null)
            {
                livro = livros.Find(l => l.Codl == codl);

                // Verifica se o livro não existe na lista
                if (livro == null)
                {
                    livro = new Livro {
                    Codl = (int)reader["Codl"],
                    Titulo = reader["Titulo"]?.ToString() ?? string.Empty,
                    Editora = reader["Editora"]?.ToString() ?? string.Empty,
                    Edicao = (int)reader["Edicao"],
                    AnoPublicacao = reader["AnoPublicacao"]?.ToString() ?? string.Empty
                    };

                    livros.Add(livro);
                }
            }

            return livro;
        }

        private Autor? criarOuObterAutor(SqlDataReader reader, Livro? livro, List<Autor> autores)
        {
            var codAu = (int?)(reader["Autor_CodAu"] == DBNull.Value ? null : Convert.ToInt32(reader["Autor_CodAu"]));
            Autor? autor = null;
            
            if (codAu != null)
            {
                autor = autores.Find(a => a.CodAu == codAu);

                // Verifica se o autor não existe no vetor
                if (autor == null)
                {
                    autor = new Autor
                    {
                        CodAu = (int)codAu,
                        Nome = reader["AutorNome"]?.ToString() ?? string.Empty
                    };

                    autores.Add(autor);
                }

                autor.addLivro(livro);

                if (livro != null)
                    livro.addAutor(autor);
            }

            return autor;
        }

        private void criarAssuntoLivro(SqlDataReader reader, Livro? livro)
        {
            var codAs = (int?)(reader["Assunto_CodAs"] == DBNull.Value ? null : Convert.ToInt32(reader["Assunto_CodAs"]));
            Assunto? assunto = null;
            
            if (codAs != null)
            {
                assunto = new Assunto
                {
                    CodAs = (int)codAs,
                    Descricao = reader["AssuntoDescricao"]?.ToString() ?? string.Empty
                };
            }

            if (livro != null)
                livro.addAssunto(assunto);
        }

        private void criarPrecoLivro(SqlDataReader reader, Livro? livro)
        {
            var codFc = (int?)(reader["FormaCompra_CodFc"] == DBNull.Value ? null : Convert.ToInt32(reader["FormaCompra_CodFc"]));

            LivroPreco? livroPreco = null;
            
            if (codFc != null && livro != null)
            {
                livroPreco = new LivroPreco
                {
                    Livro_Codl = livro.Codl,
                    FormaCompra_CodFc = (int)codFc,
                    FormaCompra = new FormaCompra
                    {
                        CodFc = (int)codFc,
                        Descricao = reader["FormaCompraDescricao"]?.ToString() ?? string.Empty
                    },
                    Preco = (decimal)reader["Valor"]
                };
                
                if (livro != null)
                    livro.addPreco(livroPreco);
            }
        }

        public void Adicionar(Livro livro)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        var sql = @"INSERT INTO Livro (Titulo, Editora, Edicao, AnoPublicacao) 
                                    OUTPUT INSERTED.Codl 
                                    VALUES (@titulo, @editora, @edicao, @ano)";

                        int novoIdLivro;

                        using (var cmd = new SqlCommand(sql, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@titulo", livro.Titulo);
                            cmd.Parameters.AddWithValue("@editora", livro.Editora);
                            cmd.Parameters.AddWithValue("@edicao", livro.Edicao);
                            cmd.Parameters.AddWithValue("@ano", livro.AnoPublicacao);

                            novoIdLivro = (int)cmd.ExecuteScalar();
                        }

                        AdicionarLivrosAutores(livro, conn, trans, novoIdLivro);
                        AdicionarLivrosAssuntos(livro, conn, trans, novoIdLivro);
                        AdicionarLivrosPrecos(livro, conn, trans, novoIdLivro);

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        private void AdicionarLivrosAutores(Livro livro, SqlConnection conn, SqlTransaction trans, int novoIdLivro)
        {
            foreach (var autorId in livro.AutoresIds)
            {
                var sqlAutor = "INSERT INTO Livro_Autor (Livro_Codl, Autor_CodAu) VALUES (@livroId, @autorId)";
                using (var cmdAutor = new SqlCommand(sqlAutor, conn, trans))
                {
                    cmdAutor.Parameters.AddWithValue("@livroId", novoIdLivro);
                    cmdAutor.Parameters.AddWithValue("@autorId", autorId);
                    cmdAutor.ExecuteNonQuery();
                }
            }
        }

        private void AdicionarLivrosAssuntos(Livro livro, SqlConnection conn, SqlTransaction trans, int novoIdLivro)
        {
            foreach (var assuntoId in livro.AssuntosIds)
            {
                var sqlAssunto = "INSERT INTO Livro_Assunto (Livro_Codl, Assunto_CodAs) VALUES (@livroId, @assuntoId)";
                using (var cmdAssunto = new SqlCommand(sqlAssunto, conn, trans))
                {
                    cmdAssunto.Parameters.AddWithValue("@livroId", novoIdLivro);
                    cmdAssunto.Parameters.AddWithValue("@assuntoId", assuntoId);
                    cmdAssunto.ExecuteNonQuery();
                }
            }
        }

        private void AdicionarLivrosPrecos(Livro livro, SqlConnection conn, SqlTransaction trans, int novoIdLivro)
        {
            foreach (var livroPreco in livro.Precos)
            {
                var codFc = (livroPreco.FormaCompra_CodFc == 0 ? livroPreco.FormaCompra.CodFc : livroPreco.FormaCompra_CodFc);

                var sqlAssunto = "INSERT INTO Livro_Preco (Livro_Codl, FormaCompra_CodFc, Valor) VALUES (@livroId, @formaCompraId, @valor)";
                var cmdAssunto = new SqlCommand(sqlAssunto, conn, trans);
                cmdAssunto.Parameters.AddWithValue("@livroId", novoIdLivro);
                cmdAssunto.Parameters.AddWithValue("@formaCompraId", codFc);
                cmdAssunto.Parameters.AddWithValue("@valor", livroPreco.Preco);
                cmdAssunto.ExecuteNonQuery();
            }
        }

        private void ExcluirRelacionamentosLivro(Livro livro, SqlConnection conn, SqlTransaction trans)
        {
            var sql = "DELETE FROM Livro_Autor WHERE Livro_Codl = @livroId";
            var cmd = new SqlCommand(sql, conn, trans);
            cmd.Parameters.AddWithValue("@livroId", livro.Codl);
            cmd.ExecuteNonQuery();

            sql = "DELETE FROM Livro_Assunto WHERE Livro_Codl = @livroId";
            cmd = new SqlCommand(sql, conn, trans);
            cmd.Parameters.AddWithValue("@livroId", livro.Codl);
            cmd.ExecuteNonQuery();

            sql = "DELETE FROM Livro_Preco WHERE Livro_Codl = @livroId";
            cmd = new SqlCommand(sql, conn, trans);
            cmd.Parameters.AddWithValue("@livroId", livro.Codl);
            cmd.ExecuteNonQuery();
        }

        public void Atualizar(Livro livro)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        var sql = "UPDATE Livro SET Titulo = @titulo, Editora = @editora, Edicao = @edicao, AnoPublicacao = @AnoPublicacao WHERE Codl = @Id";
                        var cmd = new SqlCommand(sql, conn, trans);
                        cmd.Parameters.AddWithValue("@Titulo", livro.Titulo);
                        cmd.Parameters.AddWithValue("@Editora", livro.Editora);
                        cmd.Parameters.AddWithValue("@Edicao", livro.Edicao);
                        cmd.Parameters.AddWithValue("@AnoPublicacao", livro.AnoPublicacao);
                        cmd.Parameters.AddWithValue("@Id", livro.Codl);
                        cmd.ExecuteNonQuery();

                        ExcluirRelacionamentosLivro(livro, conn, trans);
                        AdicionarLivrosAutores(livro, conn, trans, livro.Codl);
                        AdicionarLivrosAssuntos(livro, conn, trans, livro.Codl);
                        AdicionarLivrosPrecos(livro, conn, trans, livro.Codl);

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Excluir(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Livro WHERE Codl = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<Autor> ListarDadosDaView()
        {
            var livros = new List<Livro>();
            var autores = new List<Autor>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM vw_RelatorioLivros ORDER BY AutorNome, Titulo", conn);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Livro? livro = criarOuObterLivro(reader, livros);
                        
                        criarOuObterAutor(reader, livro, autores);
                        criarAssuntoLivro(reader, livro);
                        criarPrecoLivro(reader, livro);
                    }
                }
            }

            return autores;
        }
    }
}