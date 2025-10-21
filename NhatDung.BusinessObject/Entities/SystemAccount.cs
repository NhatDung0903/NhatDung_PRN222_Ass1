using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhatDung.BusinessObject.Entities;

[Table("SystemAccount")]
public class SystemAccount
{
    public SystemAccount()
    {
        CreatedNewsArticles = new HashSet<NewsArticle>();
        UpdatedNewsArticles = new HashSet<NewsArticle>();
    }

    [Key]
    [Column("AccountID")]
    public short AccountId { get; set; }

    [StringLength(100)]
    [Column("AccountName")]
    public string? AccountName { get; set; }

    [EmailAddress]
    [StringLength(70)]
    [Column("AccountEmail")]
    public string? AccountEmail { get; set; }

    [Column("AccountRole")]
    public int? AccountRole { get; set; }

    [StringLength(70)]
    [Column("AccountPassword")]
    public string? AccountPassword { get; set; }

    public ICollection<NewsArticle> CreatedNewsArticles { get; set; }

    public ICollection<NewsArticle> UpdatedNewsArticles { get; set; }
}
