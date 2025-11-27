using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("PlanningType")]
public partial class PlanningType
{
    public string Type { get; set; } = null!;

    public virtual ICollection<Planning> Plannings { get; set; } = new List<Planning>();
}
