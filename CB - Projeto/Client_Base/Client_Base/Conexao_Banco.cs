using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Client_Base
{
    internal class Conexao_Banco
    {
        public static string Conexao = "Server=localhost;Database=client_base;User=root;Password= ;";

        public MySqlConnection Abrir_Conexao()
        {
            MySqlConnection conexao = new MySqlConnection(Conexao);
            try
            {
                conexao.Open();
                return conexao;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erro ao conectar: " + ex.Message);
                return null;
            }
        }

        public void Fechar_Conexao(MySqlConnection conexao)
        {
            if (conexao != null && conexao.State == System.Data.ConnectionState.Open)
            {
                conexao.Close();
            }
        }
    }
}
