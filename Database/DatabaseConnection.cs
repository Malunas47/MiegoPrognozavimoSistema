using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace MiegoPrognozavimoSistema.Database
{
    public static class DatabaseConnection
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString =
                Environment.GetEnvironmentVariable("MIEGO_DB_CONNECTION")
                ?? "server=localhost;database=miego_trumes_prognozavimo_informacine_sistema;uid=root;pwd=;";

            return new MySqlConnection(connectionString);
        }
    }
}
