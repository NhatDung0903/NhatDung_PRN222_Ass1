namespace NhatDungMVC.Models.Dtos;

public class NewsListItemDto
{
    public string NewsArticleId { get; init; } = string.Empty;
    public string? NewsTitle { get; init; }
    public string Headline { get; init; } = string.Empty;
    public string? CategoryName { get; init; }
    public short? CategoryId { get; init; }
    public DateTime? CreatedDate { get; init; }
    public bool? NewsStatus { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public string? NewsContent { get; init; }
    public string? NewsSource { get; init; }
    public List<string> Tags { get; init; } = new();
    public List<int> TagIds { get; init; } = new();
}
