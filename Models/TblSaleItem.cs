using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblSaleItem
{
    public int Id { get; set; }

    public int? SaleId { get; set; }

    public int? ProductId { get; set; }

    public decimal? Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? LineTotal { get; set; }

    public string? BarcodeScaned { get; set; }

    public string? Remarks { get; set; }

    public virtual TblProduct? Product { get; set; }
}
