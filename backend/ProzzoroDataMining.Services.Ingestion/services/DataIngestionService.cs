using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.others;
using ProzzoroDataMining.Services.Ingestion.others.intefaces;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;
using ProzzoroDataMining.Services.Ingestion.services.intefaces;

namespace ProzzoroDataMining.Services.Ingestion.services;

public class DataIngestionService: IDataIngestionService
{
    private readonly ImportStatusCache cache;
    private readonly IImportHistoryRepository importHistoryRepository;
    private readonly ITenderRequests tenderRequests;
    private readonly IConcurrencyLimiter limiter;
    private readonly ITenderService tenderService;

    public DataIngestionService(ImportStatusCache cache,
        IImportHistoryRepository importHistoryRepository,
        ITenderRequests tenderRequests,
        IConcurrencyLimiter limiter,
        ITenderService tenderService)
    {
        this.cache = cache;
        this.importHistoryRepository = importHistoryRepository;
        this.tenderRequests = tenderRequests;
        this.limiter = limiter;
        this.tenderService = tenderService;
    }


    public async Task LoadData()
    {
        var status = cache.GetStatus();
        DateTime? lastLoad = null;
        if (status is null)
        {
            var importData = await importHistoryRepository.GetLastImport();
            lastLoad = importData?.Date ?? null;
        }
        else if (status == ImportStatus.inProgress)
        {
            return;
        }

        var taskImportDate =  importHistoryRepository.AddImport(DateTime.UtcNow);
        var tenders = await tenderRequests.GetTenderList();
        var tasks = new List<Task>();
        foreach (var tender in tenders.Data)
        {
            if (lastLoad.HasValue && lastLoad < tender.DateModified)
            {
                continue;
            }

            tasks.Add(limiter.ExecuteAsync(() => tenderService.Add(tender.Id)));
        }
        
        await Task.WhenAll(tasks);
        await Task.WhenAll(taskImportDate);
        await importHistoryRepository.UpdateImport(ImportStatus.completed);
        cache.ClearStatus();
    }
}