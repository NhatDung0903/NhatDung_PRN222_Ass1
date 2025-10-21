using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhatDung.BusinessObject.Entities;

[Table("NewsArticle")]
public class NewsArticle
{
    public NewsArticle()
    {
        NewsTags = new HashSet<NewsTag>();
    }

    [Key]
    [Column("NewsArticleID")]
    [StringLength(20)]
    public string NewsArticleId { get; set; } = string.Empty;

    [StringLength(400)]
    public string? NewsTitle { get; set; }

    [Required]
    [StringLength(150)]
    public string Headline { get; set; } = string.Empty;

    public DateTime? CreatedDate { get; set; }

    [Column("NewsContent")]
    [StringLength(4000)]
    public string? NewsContent { get; set; }

    [Column("NewsSource")]
    [StringLength(400)]
    public string? NewsSource { get; set; }

    [Column("CategoryID")]
    public short? CategoryId { get; set; }

    [Column("NewsStatus")]
    public bool? NewsStatus { get; set; }

    [Column("CreatedByID")]
    public short? CreatedById { get; set; }

    [Column("UpdatedByID")]
    public short? UpdatedById { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public Category? Category { get; set; }

    [ForeignKey(nameof(CreatedById))]
    public SystemAccount? CreatedBy { get; set; }

    [ForeignKey(nameof(UpdatedById))]
    public SystemAccount? UpdatedBy { get; set; }

    public ICollection<NewsTag> NewsTags { get; set; }
}
