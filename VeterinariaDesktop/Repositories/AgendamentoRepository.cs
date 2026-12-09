
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using VeterinariaDesktop.Data;
using VeterinariaDesktop.Models;

namespace VeterinariaDesktop.Repositories
{
    internal class AgendamentoRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public AgendamentoRepository()
        {
            _connectionFactory = new SqlConnectionFactory();
        }

        public List<Agendamento> ListarTodos()
        {
            List<Agendamento> agendamentos = new List<Agendamento>();

            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
                SELECT
                    A.Id,
                    A.Protocolo,
                    A.Data,
                    A.fk_Pet_Id,
                    P.Nome AS NomePet,
                    T.Nome AS NomeTutor,
                    T.Sobrenome AS SobrenomeTutor
                FROM Agendamento A
                INNER JOIN Pet P ON A.fk_Pet_Id = P.Id
                INNER JOIN Tutor T ON P.fk_Tutor_Id = T.Id
                ORDER BY A.Data";

            using var comando = new SqlCommand(sql, conexao);
            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                agendamentos.Add(MapearAgendamento(reader));
            }

            return agendamentos;
        }

        public List<Agendamento> Buscar(string pesquisa)
        {
            List<Agendamento> agendamentos = new List<Agendamento>();

            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
                SELECT
                    A.Id,
                    A.Protocolo,
                    A.Data,
                    A.fk_Pet_Id,
                    P.Nome AS NomePet,
                    T.Nome AS NomeTutor,
                    T.Sobrenome AS SobrenomeTutor
                FROM Agendamento A
                INNER JOIN Pet P ON A.fk_Pet_Id = P.Id
                INNER JOIN Tutor T ON P.fk_Tutor_Id = T.Id
                WHERE
                    A.Protocolo LIKE @Pesquisa
                    OR P.Nome LIKE @Pesquisa
                    OR T.Nome LIKE @Pesquisa
                    OR T.Sobrenome LIKE @Pesquisa
                ORDER BY A.Data";

            using var comando = new SqlCommand(sql, conexao);
            comando.Parameters.Add("@Pesquisa", System.Data.SqlDbType.VarChar, 100).Value = $"%{pesquisa.Trim()}%";

            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                agendamentos.Add(MapearAgendamento(reader));
            }

            return agendamentos;
        }

        public bool Excluir(int id)
        {
            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"DELETE FROM Agendamento WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexao);
            comando.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;

            int linhasAfetadas = comando.ExecuteNonQuery();

            return linhasAfetadas > 0;
        }

       /* public bool Atualizar(Agendamento agendamento)
        {
            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
                UPDATE Agendamento
                SET Data = @Data,
                    fk_Pet_Id = @fk_Pet_Id
                WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@Data", System.Data.SqlDbType.DateTime).Value = agendamento.Data;
            comando.Parameters.Add("@fk_Pet_Id", System.Data.SqlDbType.Int).Value = agendamento.fk_Pet_Id;
            comando.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = agendamento.Id;

            int linhasAfetadas = comando.ExecuteNonQuery();

            return linhasAfetadas > 0;
        }*/

        public bool Cadastrar(Agendamento agendamento)
        {
            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
                INSERT INTO Agendamento (Protocolo, Data, fk_Pet_Id)
                VALUES (@Protocolo, @Data, @fk_Pet_Id)";

            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@Data", System.Data.SqlDbType.DateTime).Value = agendamento.Data;
            comando.Parameters.Add("@Protocolo", System.Data.SqlDbType.VarChar, 10).Value = agendamento.Protocolo;
            comando.Parameters.Add("@fk_Pet_Id", System.Data.SqlDbType.Int).Value = agendamento.fk_Pet_Id;

            int linhasAfetadas = comando.ExecuteNonQuery();

            return linhasAfetadas > 0;
        }

        private Agendamento MapearAgendamento(SqlDataReader reader)
        {
            return new Agendamento
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Protocolo = reader["Protocolo"] as string ?? string.Empty,
                Data = reader.GetDateTime(reader.GetOrdinal("Data")),
                fk_Pet_Id = reader.GetInt32(reader.GetOrdinal("fk_Pet_Id")),

                Pet = new Pet
                {
                    Id = reader.GetInt32(reader.GetOrdinal("fk_Pet_Id")),
                    Nome = reader["NomePet"] as string ?? string.Empty,

                    Tutor = new Tutor
                    {
                        Nome = reader["NomeTutor"] as string ?? string.Empty,
                        Sobrenome = reader["SobrenomeTutor"] as string ?? string.Empty
                    }
                }
            };
        }

        public string GerarProximoProtocolo()
        {
            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
        SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(Protocolo, 3, 8))), 0) + 1
        FROM Agendamento
        WHERE Protocolo LIKE 'AG%'";

            using var comando = new SqlCommand(sql, conexao);

            int numero = Convert.ToInt32(comando.ExecuteScalar());

            return $"AG{numero:D3}";
        }
    }
}
