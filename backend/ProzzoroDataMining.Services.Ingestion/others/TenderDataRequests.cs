using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using ProzzoroDataMining.Services.Ingestion.models.definitions;
using ProzzoroDataMining.Services.Ingestion.models.DTO;
using ProzzoroDataMining.Services.Ingestion.models.DTO.TenderPreview;
using ProzzoroDataMining.Services.Ingestion.others.intefaces;

namespace ProzzoroDataMining.Services.Ingestion.others;

public class TenderDataRequests: ITenderRequests
{
    private readonly HttpClient httpClient;
    private readonly TenderSourceData tenderSourceData;
    public TenderDataRequests(IHttpClientFactory httpClientFactory, IOptions<TenderSourceData>  options)
    {
        httpClient = httpClientFactory.CreateClient();
        tenderSourceData = options.Value;
    }

    public async Task<TenderPreviewWrapperDTO> GetTenderList()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var response = await httpClient.GetFromJsonAsync<TenderPreviewWrapperDTO>(string.Concat(tenderSourceData.URL, "?descending=1"),options);
        return response;
    }
    
    public async Task<TenderPreviewWrapperDTO> GetTenderList(string offset)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var response = await httpClient.GetFromJsonAsync<TenderPreviewWrapperDTO>(string.Concat(tenderSourceData.URL, "?descending=1", "&offset=", offset),options);
        return response;
    }

    public async Task<TenderWrapperDTO> GetTender(string id)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var response = await httpClient.GetFromJsonAsync<TenderWrapperDTO>(string.Concat(tenderSourceData.URL, "/", id),options);
        return response;
    }
}