namespace NhatDung.Service.Models;

public class NewsStatisticItem
{
    public short? CreatorId { get; init; }
    public string CreatorName { get; init; } = string.Empty;
    public string CreatorEmail { get; init; } = string.Empty;
    public int TotalArticles { get; init; }
    public DateTime? LatestCreatedDate { get; init; }
}
