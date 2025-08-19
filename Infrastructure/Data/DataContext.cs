using Npgsql;

namespace Infrastructure.Data;

public class DataContext
{
    private string connectionString="Server=localhost;Database=PRODUCTS_DB;Username=postgres;Password=12345";

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
}