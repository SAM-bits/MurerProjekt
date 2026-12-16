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
            // min egen som fungere lokalt

            //IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true).Build();

            //string ConnectionString = config["SaifsConnectionString"];

            //_sql = new SqlConnection(ConnectionString);
            //_sql.Open();

            // AI oprettet for at fungere i simply , da åbentbart fungere usersecret ikke med simply da den kun fungere lokalt.

            IConfigurationRoot config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Production.json", optional: true)
            .AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true)
            .Build();

            string ConnectionString =
                config.GetConnectionString("SaifsConnectionString");

            if (string.IsNullOrEmpty(ConnectionString))
            {
                throw new Exception("ConnectionString blev ikke fundet.");
            }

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