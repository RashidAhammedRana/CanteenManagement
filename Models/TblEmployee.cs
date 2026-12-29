using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblEmployee
{
    public int Id { get; set; }

    public string? EmployeeCode { get; set; }

    public string? FullName { get; set; }

    public int? DepartmentId { get; set; }

    public string? Designation { get; set; }

    public string? Phone { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblDepartment? Department { get; set; }

    public virtual ICollection<TblCustomer> TblCustomers { get; set; } = new List<TblCustomer>();
}
