using MySql.Data.MySqlClient;
using SchedulingApp.Models;

namespace SchedulingApp.Database
{
    public class UserRepository
    {
        public User Authenticate(string username, string password)
        {
            const string query = @"
                SELECT userId, userName, active
                FROM user
                WHERE BINARY userName = @username
                  AND BINARY password = @password
                  AND active = 1;";

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            UserId = reader.GetInt32("userId"),
                            UserName = reader.GetString("userName"),
                            Active = reader.GetBoolean("active")
                        };
                    }
                }
            }

            return null;
        }
    }
}