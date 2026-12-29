using System;
using System.Collections.Generic;

namespace CMS.Models;

public partial class TblCompanyInfo
{
    public int Comid { get; set; }

    public string? ComName { get; set; }

    public string? ComContact { get; set; }

    public string? ComEmail { get; set; }

    public string? ComAddress { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }
}
