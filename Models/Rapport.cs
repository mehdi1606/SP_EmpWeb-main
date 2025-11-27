using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Rapport")]
public partial class Rapport
{
    public int Idr { get; set; }

    public string? Titre { get; set; }

    public string? Designation { get; set; }
}
