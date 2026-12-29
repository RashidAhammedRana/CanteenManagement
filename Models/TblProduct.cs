using CMS.Models;
using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblProduct
{
    public int Id { get; set; }

    public string? Sku { get; set; }

    public string? Name { get; set; }

    public int? CategoryId { get; set; }

    public int? UnitId { get; set; }

    public decimal? UnitPrice { get; set; }

    public bool? HasBarcode { get; set; }

    public bool? TrackStock { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblCategory? Category { get; set; }

    public virtual ICollection<TblInventroyTransaction> TblInventroyTransactions { get; set; } = new List<TblInventroyTransaction>();

    public virtual ICollection<TblProductBarcode> TblProductBarcodes { get; set; } = new List<TblProductBarcode>();

    public virtual ICollection<TblSaleItem> TblSaleItems { get; set; } = new List<TblSaleItem>();

    public virtual TblUnit? Unit { get; set; }
}
