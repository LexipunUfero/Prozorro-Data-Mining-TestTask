using System.Data;

namespace ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.context;

public interface IProzzoroConnectionFactory
{
    IDbConnection CreateConnection();
}