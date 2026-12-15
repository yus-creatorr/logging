using System.Data;
using Npgsql;

namespace Infrastructure.Data;

public class ApplicationDbContext
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Database=onlineshop;Username=postgres;Password=P7U0O8I9";

    public IDbConnection Connection()=> new NpgsqlConnection(_connectionString);
}
