using Npgsql;

public class DbService
{
    private readonly IConfiguration _config;

    public DbService(IConfiguration config)
    {
        _config = config;
    }

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(
            _config.GetConnectionString("DefaultConnection"));
    }
}