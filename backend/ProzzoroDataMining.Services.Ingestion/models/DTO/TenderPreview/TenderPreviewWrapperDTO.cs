namespace ProzzoroDataMining.Services.Ingestion.models.DTO.TenderPreview;

public class TenderPreviewWrapperDTO
{
    public List<TenderPreviewDTO> Data { get; set; }
    public PaginationNextPageDTO Next_page { get; set; }
}