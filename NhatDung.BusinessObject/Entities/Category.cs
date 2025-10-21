using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhatDung.BusinessObject.Entities;

[Table("Category")]
public class Category
{
    public Category()
    {
        NewsArticles = new HashSet<NewsArticle>();
        InverseParentCategory = new HashSet<Category>();
    }

    [Key]
    [Column("CategoryID")]
    public short CategoryId { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [Required]
    [Column("CategoryDesciption")]
    [StringLength(250)]
    public string CategoryDescription { get; set; } = string.Empty;

    [Column("ParentCategoryID")]
    public short? ParentCategoryId { get; set; }

    [Column("IsActive")]
    public bool? IsActive { get; set; }

    [ForeignKey(nameof(ParentCategoryId))]
    public Category? ParentCategory { get; set; }

    public ICollection<Category> InverseParentCategory { get; set; }

    public ICollection<NewsArticle> NewsArticles { get; set; }
}
