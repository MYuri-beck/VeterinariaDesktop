using Microsoft.Data.SqlClient;
using VeterinariaDesktop.Data;
using VeterinariaDesktop.Models;

namespace VeterinariaDesktop.Repositories;

public class TutorRepository
{



    private readonly SqlConnectionFactory _connectionFactory;

    public TutorRepository()
    {
        _connectionFactory = new SqlConnectionFactory();
    }

    public List<Tutor> ListarTodos()
    {
        List<Tutor> tutores = new List<Tutor>();

        using (SqlConnection conexao = _connectionFactory.CreateConnection())
        {
            conexao.Open();

            string sql = @"SELECT Id, Nome, Sobrenome, CPF, Endereco, Telefone, Email
                       FROM Tutor
                       ORDER BY Nome";

            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Tutor tutor = new Tutor
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nome = reader["Nome"] as string ?? string.Empty,
                            Sobrenome = reader["Sobrenome"] as string ?? string.Empty,
                            CPF = reader["CPF"] as string ?? string.Empty,
                            Endereco = reader["Endereco"] as string ?? string.Empty,
                            Telefone = reader["Telefone"] as string ?? string.Empty,
                            Email = reader["Email"] as string ?? string.Empty
                        };

                        tutores.Add(tutor);
                    }
                }
            }
        }

        return tutores;
    }
    //Métodos de fucnionamento do sistemas
    public List<Tutor> Buscar(String? busca)
    {
        List<Tutor> tutores = new List<Tutor>();

        using var conexao = _connectionFactory.CreateConnection();
        conexao.Open();

        string sql = @"select *  from Tutor where Nome like @busca or Sobrenome like @busca or concat (Nome, ' ', Sobrenome) like @busca or CPF like @busca order by Nome";
        using var comando = new SqlCommand(sql, conexao);

        comando.Parameters.Add("@busca", System.Data.SqlDbType.VarChar, 101).Value = $"%{busca.Trim()}%";

        using var reader = comando.ExecuteReader();

        while (reader.Read())
        {
            Tutor tutor = new Tutor
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Nome = reader["Nome"] as string ?? string.Empty,
                Sobrenome = reader["Sobrenome"] as string ?? string.Empty,
                CPF = reader["CPF"] as string ?? string.Empty,
                Endereco = reader["Endereco"] as string ?? string.Empty,
                Telefone = reader["Telefone"] as string ?? string.Empty,
                Email = reader["Email"] as string ?? string.Empty
            };

            tutores.Add(tutor);
        }
        return tutores;
    }
    public bool Atualizar(Tutor tutor)
    {
        using var conexao = _connectionFactory.CreateConnection();

        conexao.Open();

        string sql = @"UPDATE Tutor
                   SET Nome = @Nome,
                       Sobrenome = @Sobrenome,
                       CPF = @CPF,
                       Endereco = @Endereco,
                       Telefone = @Telefone,
                       Email = @Email
                   WHERE Id = @Id";

        using var comando = new SqlCommand(sql, conexao);

        comando.Parameters.Add("@Nome", System.Data.SqlDbType.VarChar, 50).Value = tutor.Nome;
        comando.Parameters.Add("@Sobrenome", System.Data.SqlDbType.VarChar, 50).Value = tutor.Sobrenome;
        comando.Parameters.Add("@CPF", System.Data.SqlDbType.VarChar, 11).Value = tutor.CPF;
        comando.Parameters.Add("@Endereco", System.Data.SqlDbType.VarChar, 150).Value = tutor.Endereco;
        comando.Parameters.Add("@Telefone", System.Data.SqlDbType.VarChar, 150).Value = tutor.Telefone;
        comando.Parameters.Add("@Email", System.Data.SqlDbType.VarChar, 150).Value = tutor.Email;
        comando.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = tutor.Id;

        int linhasAfetadas = comando.ExecuteNonQuery();

        return linhasAfetadas > 0;

        
    }

    public bool Excluir(int id)
    {
        using var conexao = _connectionFactory.CreateConnection();
        conexao.Open();

        string sql = "delete from Tutor where id = @Id";

        using var comando = new SqlCommand(sql, conexao);

        comando.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;

        int linhasAfetadas = comando.ExecuteNonQuery();
        return linhasAfetadas > 0;
    }

    public bool Cadastrar(Tutor tutor)
    {
        using var conexao = _connectionFactory.CreateConnection();

        conexao.Open();
        string sql = "Insert Into Tutor (Nome, Sobrenome, CPF,Endereco,Telefone,Email) values (@Nome, @Sobrenome, @CPF,@Endereco,@Telefone,@Email)";

        using var comando = new SqlCommand(sql, conexao);

        comando.Parameters.Add("@Nome", System.Data.SqlDbType.VarChar, 50).Value = tutor.Nome;
        comando.Parameters.Add("@Sobrenome", System.Data.SqlDbType.VarChar, 50).Value = tutor.Sobrenome;
        comando.Parameters.Add("@CPF", System.Data.SqlDbType.VarChar, 11).Value = tutor.CPF;
        comando.Parameters.Add("@Endereco", System.Data.SqlDbType.VarChar, 150).Value = tutor.Endereco;
        comando.Parameters.Add("@Telefone", System.Data.SqlDbType.VarChar, 150).Value = tutor.Telefone;
        comando.Parameters.Add("@Email", System.Data.SqlDbType.VarChar, 150).Value = tutor.Email;

        int linhasAfetadas = comando.ExecuteNonQuery();

        return linhasAfetadas > 0;
    }
}


