using Microsoft.Data.SqlClient;
using CadastroLivros.API.Models;

namespace CadastroLivros.API.Repositories
{
    public class FormaCompraRepository : IFormaCompraRepository
    {
        private readonly string _connectionString = string.Empty;

        public FormaCompraRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' não encontrada.");
        }

        public IEnumerable<FormaCompra> ObterTodos()
        {
            var lista = new List<FormaCompra>();

            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "SELECT CodFc, Descricao FROM Forma_Compra ORDER BY Descricao";
                var cmd = new SqlCommand(sql, conn);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new FormaCompra
                        {
                            CodFc = (int)reader["CodFc"],
                            Descricao = reader["Descricao"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }
            return lista;
        }

        public void Adicionar(FormaCompra formaCompra)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "INSERT INTO Forma_Compra (Descricao) VALUES (@Descricao)";
                var cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@Descricao", formaCompra.Descricao);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public FormaCompra ObterPorId(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "SELECT CodFc, Descricao FROM Forma_Compra WHERE CodFc = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new FormaCompra {
                            CodFc = (int)reader["CodFc"],
                            Descricao = reader["Descricao"]?.ToString() ?? string.Empty
                        };
                    }
                }
            }
            return null;
        }

        public void Atualizar(FormaCompra formaCompra)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "UPDATE Forma_Compra SET Descricao = @Descricao WHERE CodFc = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Descricao", formaCompra.Descricao);
                cmd.Parameters.AddWithValue("@Id", formaCompra.CodFc);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Forma_Compra WHERE CodFc = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}