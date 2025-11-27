using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Categorie")]
public partial class Categorie1
{
    public string Categorie { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<Planning> Plannings { get; set; } = new List<Planning>();
}
