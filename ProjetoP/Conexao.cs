using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;

namespace ProjetoP.Data
{
    public class Conexao
    {
        private readonly string connectionString = "Persist Security Info=False;Initial Catalog=ProjetoP;Data Source=BRE203D075656\\SQLEXPRESS01\\";

        private SqlConnection conn;

        public void Conectar()
        {
            conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                Console.WriteLine("Conexão estabelecida com sucesso!");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Erro ao conectar ao banco de dados: " + ex.Message);
            }
        }

        public void Desconectar()
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
                Console.WriteLine("Conexão encerrada!");
            }
        }

        public SqlConnection GetConnection()
        {
            return conn;
        }
    }
}
