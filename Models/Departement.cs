using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Departement")]
public partial class Departement
{
    [Key]
    public string Dept { get; set; } 

    public int? Target_Hs { get; set; }

    public int? Target_Chomage { get; set; }

    public virtual ICollection<Approbation> Approbations { get; set; } = new List<Approbation>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<Planning> Plannings { get; set; } = new List<Planning>();
}
