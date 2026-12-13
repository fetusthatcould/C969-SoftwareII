using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace SchedulingApp.Database
{
    public static class DbConnection
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["ClientScheduleDb"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}