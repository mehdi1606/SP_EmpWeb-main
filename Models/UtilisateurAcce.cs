using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("UtilisateurAcce")]
public partial class UtilisateurAcce
{
    public int IdAu { get; set; }

    public string? Utilisateur { get; set; }

    public string? Acces { get; set; }

    public Acce Acce { get; set; }

    public Utilisateur1 Utilisateur1 { get; set; }
}
