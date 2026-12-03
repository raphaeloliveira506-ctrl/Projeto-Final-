using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace ProjetoFinal
{
    // Toda a comunicação com o banco de dados fica nesta classe
    public static class Banco
    {
        // O arquivo do banco fica na mesma pasta do programa (.exe)
        private static readonly string Conexao =
            "Data Source=" + Path.Combine(AppContext.BaseDirectory, "basquete.db");

        private static SqliteConnection Abrir()
        {
            var conexao = new SqliteConnection(Conexao);
            conexao.Open();
            return conexao;
        }

        // Cria a tabela na primeira vez que o programa é aberto
        public static void CriarTabela()
        {
            using var conexao = Abrir();
            using var comando = conexao.CreateCommand();
            comando.CommandText = @"
                CREATE TABLE IF NOT EXISTS Jogadores (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nome   TEXT    NOT NULL,
                    Idade  INTEGER NOT NULL,
                    Time   TEXT    NOT NULL,
                    Camisa INTEGER NOT NULL
                );";
            comando.ExecuteNonQuery();
        }

        public static void Cadastrar(Jogador jogador)
        {
            using var conexao = Abrir();
            using var comando = conexao.CreateCommand();
            comando.CommandText =
                "INSERT INTO Jogadores (Nome, Idade, Time, Camisa) " +
                "VALUES ($nome, $idade, $time, $camisa);";
            AdicionarParametros(comando, jogador);
            comando.ExecuteNonQuery();
        }

        public static void Alterar(Jogador jogador)
        {
            using var conexao = Abrir();
            using var comando = conexao.CreateCommand();
            comando.CommandText =
                "UPDATE Jogadores SET Nome = $nome, Idade = $idade, " +
                "Time = $time, Camisa = $camisa WHERE Id = $id;";
            AdicionarParametros(comando, jogador);
            comando.Parameters.AddWithValue("$id", jogador.Id);
            comando.ExecuteNonQuery();
        }

        public static void Excluir(int id)
        {
            using var conexao = Abrir();
            using var comando = conexao.CreateCommand();
            comando.CommandText = "DELETE FROM Jogadores WHERE Id = $id;";
            comando.Parameters.AddWithValue("$id", id);
            comando.ExecuteNonQuery();
        }

        // Busca por parte do nome ou do time. Texto vazio traz todos.
        public static List<Jogador> Buscar(string texto)
        {
            var lista = new List<Jogador>();

            using var conexao = Abrir();
            using var comando = conexao.CreateCommand();
            comando.CommandText =
                "SELECT Id, Nome, Idade, Time, Camisa FROM Jogadores " +
                "WHERE Nome LIKE $texto OR Time LIKE $texto " +
                "ORDER BY Nome;";
            comando.Parameters.AddWithValue("$texto", "%" + texto + "%");

            using var leitor = comando.ExecuteReader();
            while (leitor.Read())
            {
                lista.Add(new Jogador
                {
                    Id = leitor.GetInt32(0),
                    Nome = leitor.GetString(1),
                    Idade = leitor.GetInt32(2),
                    Time = leitor.GetString(3),
                    Camisa = leitor.GetInt32(4)
                });
            }

            return lista;
        }

        // Os parâmetros evitam erros com aspas e ataques de SQL Injection
        private static void AdicionarParametros(SqliteCommand comando, Jogador jogador)
        {
            comando.Parameters.AddWithValue("$nome", jogador.Nome);
            comando.Parameters.AddWithValue("$idade", jogador.Idade);
            comando.Parameters.AddWithValue("$time", jogador.Time);
            comando.Parameters.AddWithValue("$camisa", jogador.Camisa);
        }
    }
}
