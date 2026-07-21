using ProzzoroDataMining.Services.Ingestion.models.DTO;
using ProzzoroDataMining.Services.Ingestion.models.DTO.TenderPreview;

namespace ProzzoroDataMining.Services.Ingestion.others.intefaces;

public interface ITenderRequests
{
    Task<TenderPreviewWrapperDTO> GetTenderList();
    Task<TenderPreviewWrapperDTO> GetTenderList(string offset);
    Task<TenderWrapperDTO> GetTender(string id);
}