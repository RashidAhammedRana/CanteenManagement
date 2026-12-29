using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblCategory
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TblProduct> TblProducts { get; set; } = new List<TblProduct>();
}
