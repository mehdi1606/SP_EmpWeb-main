using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Approbation_Historique")]
public partial class ApprobationHistorique
{
    public int IdAh { get; set; }

    public int? IdP { get; set; }

    public int? Niveau { get; set; }

    public string? Approbateur { get; set; }

    public DateTime? Date { get; set; }

    public bool? Approuve { get; set; }

    public Planning Planning { get; set; }
}
