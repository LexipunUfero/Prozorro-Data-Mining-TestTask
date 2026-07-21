using System.Net;
using Microsoft.Extensions.Options;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.DTO.TenderPreview;
using ProzzoroDataMining.Services.Ingestion.others;
using ProzzoroDataMining.Services.Ingestion.others.intefaces;
using ProzzoroDataMining.Services.Ingestion.repositories.dabberContext.entities;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;
using ProzzoroDataMining.Services.Ingestion.services.intefaces;

namespace ProzzoroDataMining.Services.Ingestion.services;

public class DataIngestionService : IDataIngestionService
{
    private readonly ImportStatusCache cache;
    private readonly IImportHistoryRepository importHistoryRepository;
    private readonly ITenderRequests tenderRequests;
    private readonly IConcurrencyLimiter limiter;
    private readonly ITenderService tenderService;
    private readonly ILogger<DataIngestionService> logger;
    private readonly IAnalyticRepository analyticRepository;
    public DataIngestionService(ImportStatusCache cache,
        IImportHistoryRepository importHistoryRepository,
        ITenderRequests tenderRequests,
        IConcurrencyLimiter limiter,
        ITenderService tenderService,
        ILogger<DataIngestionService> logger,
        IAnalyticRepository analyticRepository)
    {
        this.cache = cache;
        this.importHistoryRepository = importHistoryRepository;
        this.tenderRequests = tenderRequests;
        this.limiter = limiter;
        this.tenderService = tenderService;
        this.logger = logger;
        this.analyticRepository = analyticRepository;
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

        TenderPreviewWrapperDTO tenders = null;
        var tasks = new List<Task>();
        var startImportTime = DateTime.UtcNow;
        logger.LogInformation("Importing data started at {Time}", startImportTime);
        var taskImportDate = importHistoryRepository.AddImport(startImportTime);
        var isDraft = false; 
        
        do
        {
            if (tenders != null)
            {
                tenders = await limiter.ExecuteAsync(() => tenderRequests.GetTenderList(tenders.Next_page.Offset));
            }
            else
            {
                tenders = await limiter.ExecuteAsync(() => tenderRequests.GetTenderList());
            }


            foreach (var tender in tenders.Data)
            {
                if (lastLoad.HasValue && lastLoad < tender.DateModified)
                {
                    continue;
                }

                tasks.Add(limiter.ExecuteAsync(() => tenderService.Add(tender.Id)));
                isDraft = true;
            }
        } while (tenders.Next_page != null && (lastLoad is null || tenders.Data.Last().DateModified > lastLoad));

        await Task.WhenAll(tasks);
        await Task.WhenAll(taskImportDate);
        await importHistoryRepository.UpdateImport(ImportStatus.completed);
        logger.LogInformation("Importing data completed at {Time}", DateTime.UtcNow);
        logger.LogInformation("Importing data took {Time} minutes", (DateTime.UtcNow -  startImportTime).TotalMinutes);
        
        
        if (isDraft)
        {
            analyticRepository.RefreshMaterializedTables();
        }
        cache.ClearStatus();
    }
}