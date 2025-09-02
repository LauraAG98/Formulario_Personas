using MySql.Data.MySqlClient;

namespace Datos
{
    public class ConexionDB
    {
            public MySqlConnectionStringBuilder cadenaConexion;
            public ConexionDB()
            {
                cadenaConexion = new MySqlConnectionStringBuilder()
                {
                    Server = "localhost",
                    Database = "formulario",
                    UserID = "root",
                    Password = ""
                };
            }

            public MySqlConnection GetConnection()
            {
                return new MySqlConnection(cadenaConexion.ConnectionString);
            }
    }
}
