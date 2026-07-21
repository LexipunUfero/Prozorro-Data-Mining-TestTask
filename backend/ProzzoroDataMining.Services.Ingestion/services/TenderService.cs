using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using ProzzoroDataMining.Services.Ingestion.models.DAO;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.DTO;
using ProzzoroDataMining.Services.Ingestion.models.DTO.TenderPreview;
using ProzzoroDataMining.Services.Ingestion.others;
using ProzzoroDataMining.Services.Ingestion.others.intefaces;
using ProzzoroDataMining.Services.Ingestion.repositories.interfaces;
using ProzzoroDataMining.Services.Ingestion.services.intefaces;

namespace ProzzoroDataMining.Services.Ingestion.services;

public class TenderService : ITenderService
{
    private readonly ITenderRequests tenderRequests;
    private readonly TendersFilterData filterData;
    private readonly ITenderRepository repository;

    public TenderService(ITenderRequests tenderRequests,
        IOptions<TendersFilterData> options,
        ITenderRepository repository)
    {
        this.tenderRequests = tenderRequests;
        this.filterData = options.Value;
        this.repository = repository;
    }

    public async Task<ConcurrencyLimiterSpeed?> Add(string id)
    {
        var result = new ConcurrencyLimiterSpeed();

        DateTime initial = DateTime.Now;

        var tender = await tenderRequests.GetTender(id);

        result.LoadSpeed = (DateTime.Now - initial).Milliseconds;
        initial = DateTime.Now;

        if (tender.Data.Status != filterData.Status
            || !tender.Data.DateCreated.HasValue
            || tender.Data.DateCreated.Value.Year != filterData.YearCreated
            || tender.Data.DateCreated.Value.Month != filterData.MonthCreated
            || tender.Data.Items is null
            || tender.Data.Value is null
            || tender.Data.Contracts is null
            || !tender.Data.Items.Any(el =>
                el.Classification != null && el.Classification.Id == filterData.ProcurementId))
        {
            return result;
        }

        var dao = new TenderDAO()
        {
            Id = tender.Data.Id,
            Status = tender.Data.Status,
            ProcurementItems = tender.Data.Items
                .Where(el => el.Classification != null)
                .Select(el => new ProcurementItemDAO()
                {
                    Id = el.Classification.Id,
                    Description = el.Classification.Description
                })
                .ToList(),
            Budget = new BudgetDAO()
            {
                Currency = tender.Data.Value.Currency,
                Amount = tender.Data.Value.Amount,
            },
            Contracts = tender.Data.Contracts
                .Where(el => el is { Status: "active", Value: not null })
                .Select(el =>
                    new BudgetDAO()
                    {
                        Amount = el.Value.Amount,
                        Currency = el.Value.Currency
                    }).ToList(),
            Customer = tender.Data.ProcuringEntity?.Name ,
            Suppliers = tender.Data.Awards?
                .Where(el => el is { Status: "active", Suppliers: not null })
                .SelectMany(el =>
                    el.Suppliers)
                .Select(el => el.Name)
                .ToList(),
            Created = tender.Data.DateCreated ?? default,
            Updated = tender.Data.Date ?? tender.Data.DateCreated ?? default,
        };

        await repository.Add(dao);

        result.ProcessSpeed = (DateTime.Now - initial).Milliseconds;

        return result;
    }
}