using MySqlConnector;

namespace GymManagement.Database
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            "Server=localhost;Port=3309;Database=GymManagementDB;User ID=root;Password=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using var connection = GetConnection();

                connection.Open();

                Console.WriteLine("MySQL Connection Successful!");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("MySQL Connection Failed!");
                Console.WriteLine(ex.Message);

                return false;
            }
        }
    }
}