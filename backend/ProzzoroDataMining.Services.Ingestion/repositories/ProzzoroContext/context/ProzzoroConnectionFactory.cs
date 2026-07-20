using System.Data;
using Npgsql;

namespace ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;

public class ProzzoroConnectionFactory: IProzzoroConnectionFactory
{
    private readonly string _connectionString;

    public ProzzoroConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Postgres")!;
    }

    public IDbConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}