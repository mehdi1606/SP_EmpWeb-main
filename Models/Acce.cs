using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Acces")]
public partial class Acce
{
    public string Acces { get; set; } = null!;

    public virtual ICollection<UtilisateurAcce> UtilisateurAcces { get; set; } = new List<UtilisateurAcce>();
}
