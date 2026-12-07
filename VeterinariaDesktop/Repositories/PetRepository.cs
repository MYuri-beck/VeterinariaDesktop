
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using VeterinariaDesktop.Data;
using VeterinariaDesktop.Models;

namespace VeterinariaDesktop.Repositories
{
    public class PetRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public PetRepository()
        {
            _connectionFactory = new SqlConnectionFactory();
        }

        public List<Pet> ListarTodos()
        {
            List<Pet> pets = new List<Pet>();

            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
                SELECT
                    P.Id,
                    P.Nome,
                    P.Idade,
                    P.Especie,
                    P.Raca,
                    P.Cor,
                    P.Peso,
                    P.TipoPelagem,
                    P.fk_Tutor_Id,
                    T.Nome AS NomeTutor,
                    T.Sobrenome AS SobrenomeTutor
                FROM Pet P
                INNER JOIN Tutor T ON P.fk_Tutor_Id = T.Id";

            using var comando = new SqlCommand(sql, conexao);
            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Pet pet = new Pet
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nome = reader["Nome"] as string ?? string.Empty,
                    Idade = reader.GetInt32(reader.GetOrdinal("Idade")),
                    Especie = reader["Especie"] as string ?? string.Empty,
                    Raca = reader["Raca"] as string ?? string.Empty,
                    Cor = reader["Cor"] as string ?? string.Empty,
                    Peso = reader.GetDecimal(reader.GetOrdinal("Peso")),
                    TipoPelagem = reader["TipoPelagem"] as string ?? string.Empty,

                    fk_Tutor_Id = reader.GetInt32(
                        reader.GetOrdinal("fk_Tutor_Id")),

                    Tutor = new Tutor
                    {
                        Nome = reader["NomeTutor"] as string ?? string.Empty,
                        Sobrenome = reader["SobrenomeTutor"] as string ?? string.Empty
                    }
                };

                pets.Add(pet);
            }

            return pets;
        }

        public bool Excluir(int id)
        {
            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = "delete from Pet where id = @Id";
            using var comando = new SqlCommand(sql, conexao);
            comando.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;

            int linhasAfetadas = comando.ExecuteNonQuery();
            return linhasAfetadas > 0;

        }


        public bool Cadastrar(Pet pet)
        {
            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
        INSERT INTO Pet
        (Nome, Idade, Especie, Raca, Cor, Peso, TipoPelagem, fk_Tutor_Id)
        VALUES
        (@Nome, @Idade, @Especie, @Raca, @Cor, @Peso, @TipoPelagem, @fk_Tutor_Id)";

            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@Nome", System.Data.SqlDbType.VarChar, 50).Value = pet.Nome;
            comando.Parameters.Add("@Idade", System.Data.SqlDbType.Int).Value = pet.Idade;
            comando.Parameters.Add("@Especie", System.Data.SqlDbType.VarChar, 50).Value = pet.Especie;
            comando.Parameters.Add("@Raca", System.Data.SqlDbType.VarChar, 50).Value = pet.Raca;
            comando.Parameters.Add("@Cor", System.Data.SqlDbType.VarChar, 50).Value = pet.Cor;

            var parametroPeso = comando.Parameters.Add("@Peso", System.Data.SqlDbType.Decimal);
            parametroPeso.Precision = 5;
            parametroPeso.Scale = 2;
            parametroPeso.Value = pet.Peso;

            comando.Parameters.Add("@TipoPelagem", System.Data.SqlDbType.VarChar, 50).Value = pet.TipoPelagem;

            comando.Parameters.Add("@fk_Tutor_Id", System.Data.SqlDbType.Int).Value = pet.fk_Tutor_Id;

            int linhasAfetadas = comando.ExecuteNonQuery();

            return linhasAfetadas > 0;
        }


        public bool Atualizar(Pet pet)
        {
            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
        UPDATE Pet SET
            Nome = @Nome,
            Idade = @Idade,
            Especie = @Especie,
            Raca = @Raca,
            Cor = @Cor,
            Peso = @Peso,
            TipoPelagem = @TipoPelagem,
            fk_Tutor_Id = @fk_Tutor_Id
        WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = pet.Id;
            comando.Parameters.Add("@Nome", System.Data.SqlDbType.VarChar, 50).Value = pet.Nome;
            comando.Parameters.Add("@Idade", System.Data.SqlDbType.Int).Value = pet.Idade;
            comando.Parameters.Add("@Especie", System.Data.SqlDbType.VarChar, 50).Value = pet.Especie;
            comando.Parameters.Add("@Raca", System.Data.SqlDbType.VarChar, 50).Value = pet.Raca;
            comando.Parameters.Add("@Cor", System.Data.SqlDbType.VarChar, 50).Value = pet.Cor;

            var parametroPeso = comando.Parameters.Add(
                "@Peso", System.Data.SqlDbType.Decimal);

            parametroPeso.Precision = 5;
            parametroPeso.Scale = 2;
            parametroPeso.Value = pet.Peso;

            comando.Parameters.Add("@TipoPelagem", System.Data.SqlDbType.VarChar, 50).Value = pet.TipoPelagem;

            comando.Parameters.Add("@fk_Tutor_Id", System.Data.SqlDbType.Int).Value = pet.fk_Tutor_Id;

            int linhasAfetadas = comando.ExecuteNonQuery();

            return linhasAfetadas > 0;
        }

        public List<Pet> BuscarPorCpfTutor(string cpf)
        {
            List<Pet> pets = new List<Pet>();

            using var conexao = _connectionFactory.CreateConnection();
            conexao.Open();

            string sql = @"
        SELECT
            P.Id,
            P.Nome,
            P.Idade,
            P.Especie,
            P.Raca,
            P.Cor,
            P.Peso,
            P.TipoPelagem,
            P.fk_Tutor_Id,
            T.Nome AS NomeTutor,
            T.Sobrenome AS SobrenomeTutor
        FROM Pet P
        INNER JOIN Tutor T ON P.fk_Tutor_Id = T.Id
        WHERE T.CPF LIKE @CPF";

            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@CPF", System.Data.SqlDbType.VarChar, 20)
    .Value = $"%{cpf}%";

            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Pet pet = new Pet
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nome = reader["Nome"] as string ?? string.Empty,
                    Idade = reader.GetInt32(reader.GetOrdinal("Idade")),
                    Especie = reader["Especie"] as string ?? string.Empty,
                    Raca = reader["Raca"] as string ?? string.Empty,
                    Cor = reader["Cor"] as string ?? string.Empty,
                    Peso = reader.GetDecimal(reader.GetOrdinal("Peso")),
                    TipoPelagem = reader["TipoPelagem"] as string ?? string.Empty,
                    fk_Tutor_Id = reader.GetInt32(reader.GetOrdinal("fk_Tutor_Id")),

                    Tutor = new Tutor
                    {
                        Nome = reader["NomeTutor"] as string ?? string.Empty,
                        Sobrenome = reader["SobrenomeTutor"] as string ?? string.Empty
                    }
                };

                pets.Add(pet);
            }

            return pets;
        }

    }
}

