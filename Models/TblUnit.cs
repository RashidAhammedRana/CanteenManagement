using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblUnit
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Symbol { get; set; }

    public virtual ICollection<TblProduct> TblProducts { get; set; } = new List<TblProduct>();
}
