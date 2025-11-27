using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("PlanningEmp")]
public partial class PlanningEmp
{
    public int IdPe { get; set; }

    public int? Mat { get; set; }

    public int? IdP { get; set; }

    public Planning Planning { get; set; }

    public Employee Employee { get; set; }
}
