namespace ProzzoroDataMining.Services.Ingestion.models.definitions;

public class RefreshScheduleData
{
    public TimeSpan Time { get; set; }
    public int IntervalDays { get; set; }
}