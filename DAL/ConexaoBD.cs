using System;
using MySql.Data.MySqlClient;

namespace SistemaSeguros.DAL
{
    /// <summary>
    /// Classe responsável por fornecer e gerir a ligação ao MySQL.
    /// Ajuste Server, Uid e Pwd conforme o seu ambiente.
    /// </summary>
    public static class ConexaoBD
    {
        // ALTERE estes valores conforme a sua instalação do MySQL
        private const string SERVER = "localhost";
        private const string PORTA = "3306";
        private const string BASE_DADOS = "db_seguros";
        private const string UTILIZADOR = "root";
        private const string PASSWORD = "";

        private static string ConnectionString =>
            $"Server={SERVER};Port={PORTA};Database={BASE_DADOS};Uid={UTILIZADOR};Pwd={PASSWORD};";

        public static MySqlConnection ObterConexao()
        {
            return new MySqlConnection(ConnectionString);
        }

        /// <summary>
        /// Testa a ligação à base de dados. Útil para validar configurações
        /// no arranque da aplicação.
        /// </summary>
        public static bool TestarConexao(out string mensagemErro)
        {
            mensagemErro = string.Empty;
            try
            {
                using (var conexao = ObterConexao())
                {
                    conexao.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                mensagemErro = ex.Message;
                return false;
            }
        }
    }
}
