using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblPayment
{
    public int Id { get; set; }

    public int? SaleId { get; set; }

    public byte? PaymentMethod { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? ReceivedByUserId { get; set; }

    public string? ReferenceNo { get; set; }

    public virtual TblSale? Sale { get; set; }
}
