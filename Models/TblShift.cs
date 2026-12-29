using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblShift
{
    public int Id { get; set; }

    public int? CashierId { get; set; }

    public DateTime? OpenedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public decimal? OpeningCash { get; set; }

    public decimal? ClosingCash { get; set; }

    public decimal? ExpectedCash { get; set; }

    public byte? Status { get; set; }

    public virtual TblShift? Cashier { get; set; }

    public virtual ICollection<TblShift> InverseCashier { get; set; } = new List<TblShift>();

    public virtual ICollection<TblSale> TblSales { get; set; } = new List<TblSale>();
}
