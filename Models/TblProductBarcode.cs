using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblProductBarcode
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public string? Barcode { get; set; }

    public bool? IsPrimary { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblProduct? Product { get; set; }
}
