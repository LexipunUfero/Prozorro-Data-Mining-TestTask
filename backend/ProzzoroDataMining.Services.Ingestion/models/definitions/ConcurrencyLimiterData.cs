namespace ProzzoroDataMining.Services.Ingestion.models.definitions;

public class ConcurrencyLimiterData
{
    public int? InitialThreads { get; set; }
    public int? MaxThreads { get; set; }
    public int? ThreadStep { get; set; }
    public float StepCalibration { get; set; }
    public int ThreadStepCouldown { get; set; }
}