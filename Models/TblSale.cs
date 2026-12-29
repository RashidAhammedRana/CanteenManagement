using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblSale
{
    public int Id { get; set; }

    public string? InvoiceNo { get; set; }

    public int? CustomerId { get; set; }

    public string? CashierId { get; set; }

    public int? ShiftId { get; set; }

    public DateTime? SaleDate { get; set; }

    public decimal? SubTotal { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? PaidAmount { get; set; }

    public decimal? DueAmount { get; set; }

    public byte? PaymentStatus { get; set; }

    public string? Remarks { get; set; }

    public virtual ICollection<TblPayment> TblPayments { get; set; } = new List<TblPayment>();
}
