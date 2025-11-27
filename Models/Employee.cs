using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP_Emp.Models;

[Table("Employee")]
public partial class Employee
{
    [Key]
    public int Mat { get; set; }

    public string? Nom { get; set; }

    public string? Prenom { get; set; }

    [NotMapped]
    public string FullName => $"{Nom} {Prenom}";

    public DateOnly? DateEmb { get; set; }

    public string? Dept { get; set; }

    public decimal? Sh { get; set; }

    public bool? Actif { get; set; }

    public decimal? TotalHs { get; set; }

    public decimal? TotalChomage { get; set; }

    public string? Categorie { get; set; }


    public Categorie1 Categorie1 { get; set; }

    public Departement Departement { get; set; }

    public virtual ICollection<PlanningEmp> PlanningEmps { get; set; } = new List<PlanningEmp>();
}
