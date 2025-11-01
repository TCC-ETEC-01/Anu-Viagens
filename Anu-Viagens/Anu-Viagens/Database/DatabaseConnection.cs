using MySql.Data.MySqlClient;

namespace Anu_Viagens.Database
{
    public class DatabaseConnection
    {

        private readonly string connectionString = "server=localhost; user=root; password=12345678; database=dbAnu";

        public MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
