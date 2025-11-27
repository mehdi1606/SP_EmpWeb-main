using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Planning")]
public partial class Planning
{
    [Key]
    public int IdP { get; set; }

    public DateTime? Date_Debut { get; set; }

    public DateTime? Date_Fin { get; set; }

    public TimeSpan? Heure_Debut { get; set; }

    public TimeSpan? Heure_Fin { get; set; }

    public decimal? Nb_Heure { get; set; }

    public int? Pourcentage { get; set; }

    public string? Motif { get; set; }

    public string? Type { get; set; }

    public string? Dept { get; set; }

    public int? Nb_Emp { get; set; }
    [NotMapped]
    public List<int> SelectedEmployees { get; set; } = new List<int>();

    public decimal? Total_Hr { get; set; }

    public decimal? Prevision { get; set; }

    public int? NiveauApproval { get; set; }

    public string? Status { get; set; }

    public bool? Confirme { get; set; }

    public string? Categorie { get; set; }

    public string? Demandeur { get; set; }

    public virtual ICollection<ApprobationHistorique> ApprobationHistoriques { get; set; } = new List<ApprobationHistorique>();

    public Categorie1 Categorie1 { get; set; }

    public Departement Departement { get; set; }

    public virtual ICollection<PlanningEmp> PlanningEmps { get; set; } = new List<PlanningEmp>();

    public PlanningType PlanningType { get; set; }
}
