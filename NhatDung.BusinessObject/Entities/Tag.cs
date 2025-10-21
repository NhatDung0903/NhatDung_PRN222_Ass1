using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhatDung.BusinessObject.Entities;

[Table("Tag")]
public class Tag
{
    public Tag()
    {
        NewsTags = new HashSet<NewsTag>();
    }

    [Key]
    [Column("TagID")]
    public int TagId { get; set; }

    [StringLength(50)]
    public string? TagName { get; set; }

    [StringLength(400)]
    public string? Note { get; set; }

    public ICollection<NewsTag> NewsTags { get; set; }
}
