using Npgsql;

namespace APIVol
{
    public class TestConnection
    {
        public static void Test()
        {
            var connectionString = "Host=localhost;Port=5433;Database=Vol;Username=postgres;Password=123";

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("✅ Подключение к PostgreSQL успешно!");
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка подключения: {ex.Message}");
            }
        }
    }
}
