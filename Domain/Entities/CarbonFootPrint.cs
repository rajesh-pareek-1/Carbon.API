namespace Carbon.API.Domain.Entities;

public class CarbonFootPrint
{
    public int Id {get; set;}
    public string Source {get; set;} = string.Empty;
    public double ValueKgCo2 {get; set;}
    public DateTime RecordedAt {get; set;} = DateTime.UtcNow;
}