using Microsoft.Data.SqlClient;
using CadastroLivros.API.Models;

namespace CadastroLivros.API.Repositories
{
    public class AssuntoRepository : IAssuntoRepository
    {
        private readonly string _connectionString = string.Empty;

        public AssuntoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' não encontrada.");
        }

        public IEnumerable<Assunto> ObterTodos()
        {
            var lista = new List<Assunto>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "SELECT CodAs, Descricao FROM Assunto ORDER BY Descricao";
                var cmd = new SqlCommand(sql, conn);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Assunto
                        {
                            CodAs = (int)reader["CodAs"],
                            Descricao = reader["Descricao"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }
            return lista;
        }

        public void Adicionar(Assunto assunto)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Assunto (Descricao) VALUES (@Descricao)";
                var cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@Descricao", assunto.Descricao);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Assunto ObterPorId(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "SELECT CodAs, Descricao FROM Assunto WHERE CodAs = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Assunto {
                            CodAs = (int)reader["CodAs"],
                            Descricao = reader["Descricao"]?.ToString() ?? string.Empty
                        };
                    }
                }
            }
            return null;
        }

        public void Atualizar(Assunto assunto)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "UPDATE Assunto SET Descricao = @Descricao WHERE CodAs = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Descricao", assunto.Descricao);
                cmd.Parameters.AddWithValue("@Id", assunto.CodAs);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Assunto WHERE CodAs = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}