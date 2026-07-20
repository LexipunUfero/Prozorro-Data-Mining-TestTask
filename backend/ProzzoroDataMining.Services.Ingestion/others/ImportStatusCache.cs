using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.entities;

namespace ProzzoroDataMining.Services.Ingestion.others;

public class ImportStatusCache
{
    private readonly IMemoryCache cache;
    private readonly CacheKeysData cacheKeysData;

    public ImportStatusCache(IMemoryCache cache, IOptions<CacheKeysData> options)
    {
        this.cache = cache;
        cacheKeysData = options.Value;
    }

    public void SetStatus(ImportStatus status)
    {
        cache.Set(cacheKeysData.ImportStatus, status);
    }

    public ImportStatus? GetStatus()
    {
        if (cache.TryGetValue(cacheKeysData.ImportStatus, out ImportStatus? status))
        {
            return status;
        }

        return null;
    }

    public void ClearStatus()
    {
        cache.Remove(cacheKeysData.ImportStatus);
    }
}