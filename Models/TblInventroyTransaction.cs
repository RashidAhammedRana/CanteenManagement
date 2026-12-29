using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblInventroyTransaction
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public byte? TransectionType { get; set; }

    public decimal? Quantity { get; set; }

    public decimal? UnitCost { get; set; }

    public string? ReferenceType { get; set; }

    public long? ReferenceId { get; set; }

    public DateTime? TransactionDate { get; set; }

    public string? UserId { get; set; }

    public string? Remarks { get; set; }

    public virtual TblProduct? Product { get; set; }

    //public virtual AspNetUser? User { get; set; }
    public virtual ApplicationUser? User { get; set; }
}
