using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhatDung.BusinessObject.Entities;

[Table("NewsTag")]
public class NewsTag
{
    [Key]
    [Column("NewsArticleID", Order = 0)]
    [StringLength(20)]
    public string NewsArticleId { get; set; } = string.Empty;

    [Key]
    [Column("TagID", Order = 1)]
    public int TagId { get; set; }

    public NewsArticle? NewsArticle { get; set; }

    public Tag? Tag { get; set; }
}
