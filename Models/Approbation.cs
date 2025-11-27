using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Approbation")]
public partial class Approbation
{
    public int IdA { get; set; }

    public string? Dept { get; set; }

    public string? Utilisateur { get; set; }

    public int? Niveau { get; set; }

    public string? Designation { get; set; }

    public Departement Departement { get; set; }

    public Utilisateur1 Utilisateur1 { get; set; }
}
