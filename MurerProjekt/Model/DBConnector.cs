using System;
using System.Collections.Generic;
using Microsoft.SqlServer.Server;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Reflection;

namespace MurerProjekt.Model
{
    public class DBConnector
    {
        private static SqlConnection _sql;

        public static void ConnectToDB()
        {
            IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true).Build();

            string ConnectionString = config["SaifsConnectionString"];

            _sql = new SqlConnection(ConnectionString);
            _sql.Open();
        }

        public static void DisconnectToDB()
        {
            _sql.Close();
        }

        public static SqlConnection sqlConnection
        {
            get { return _sql; }
        }
    }
}