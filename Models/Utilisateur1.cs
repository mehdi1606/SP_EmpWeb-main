using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Utilisateur")]
public partial class Utilisateur1
{
    public string Utilisateur { get; set; } = null!;

    public string? MotdePasse { get; set; }

    public virtual ICollection<Approbation> Approbations { get; set; } = new List<Approbation>();

    public virtual ICollection<UtilisateurAcce> UtilisateurAcces { get; set; } = new List<UtilisateurAcce>();
}
