using Microsoft.Data.SqlClient;
using CadastroLivros.API.Models;

namespace CadastroLivros.API.Repositories
{
    public class AutorRepository : IAutorRepository
    {
        private readonly string _connectionString = string.Empty;

        public AutorRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' não encontrada.");
        }

        public IEnumerable<Autor> ObterTodos()
        {
            var lista = new List<Autor>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "SELECT CodAu, Nome FROM Autor ORDER BY Nome";
                var cmd = new SqlCommand(sql, conn);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Autor
                        {
                            CodAu = (int)reader["CodAu"],
                            Nome = reader["Nome"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }
            return lista;
        }

        public void Adicionar(Autor autor)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Autor (Nome) VALUES (@Nome)";
                var cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@Nome", autor.Nome);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Autor ObterPorId(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "SELECT CodAu, Nome FROM Autor WHERE CodAu = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Autor {
                            CodAu = (int)reader["CodAu"],
                            Nome = reader["Nome"]?.ToString() ?? string.Empty
                        };
                    }
                }
            }
            return null;
        }

        public void Atualizar(Autor autor)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "UPDATE Autor SET Nome = @Nome WHERE CodAu = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Nome", autor.Nome);
                cmd.Parameters.AddWithValue("@Id", autor.CodAu);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Autor WHERE CodAu = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}