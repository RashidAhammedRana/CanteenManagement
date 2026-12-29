using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblCustomer
{
    public int Id { get; set; }

    public string? CustomerCode { get; set; }

    public byte? CustomerType { get; set; }

    public int? EmployeeId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public decimal? CreditLimit { get; set; }

    public decimal? CurrentDue { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblEmployee? Employee { get; set; }

    public virtual ICollection<TblCustomerLedger> TblCustomerLedgers { get; set; } = new List<TblCustomerLedger>();

    public virtual ICollection<TblSale> TblSales { get; set; } = new List<TblSale>();
}
