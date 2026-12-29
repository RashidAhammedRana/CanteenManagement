using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblCustomerLedger
{
    public int Id { get; set; }

    public int? CustomerId { get; set; }

    public byte? TransactionType { get; set; }

    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public decimal? DebitAmount { get; set; }

    public decimal? CreditAmount { get; set; }

    public decimal? BalanceAfter { get; set; }

    public DateTime? TransactionDate { get; set; }

    public string? UserId { get; set; }

    public string? Remarks { get; set; }

    public virtual TblCustomer? Customer { get; set; }

    //public virtual AspNetUser? User { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
