using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblDepartment
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TblEmployee> TblEmployees { get; set; } = new List<TblEmployee>();
}
