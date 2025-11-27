using System;
using Microsoft.EntityFrameworkCore;
using SP_Emp.Models;

namespace SP_Emp.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext() { }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    
    public virtual DbSet<Approbation> Approbations { get; set; }
    public virtual DbSet<ApprobationHistorique> ApprobationHistoriques { get; set; }
    public virtual DbSet<Categorie1> Categories { get; set; }
    public virtual DbSet<Departement> Departements { get; set; }
    public virtual DbSet<Employee> Employees { get; set; }
    public virtual DbSet<Planning> Plannings { get; set; }
    public virtual DbSet<PlanningEmp> PlanningEmps { get; set; }
    public virtual DbSet<PlanningType> PlanningTypes { get; set; }
    public virtual DbSet<Rapport> Rapports { get; set; }
    public virtual DbSet<Utilisateur1> Utilisateurs { get; set; }
    public virtual DbSet<UtilisateurAcce> UtilisateurAcces { get; set; }
    public virtual DbSet<Acce> Acces { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=DB_SPEMP;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure primary keys
        modelBuilder.Entity<Acce>().HasKey(a => a.Acces);
        modelBuilder.Entity<Categorie1>().HasKey(c => c.Categorie);
        modelBuilder.Entity<Departement>().HasKey(d => d.Dept);
        modelBuilder.Entity<PlanningType>().HasKey(pt => pt.Type);
        modelBuilder.Entity<Utilisateur1>().HasKey(u => u.Utilisateur);

        // Employee relationships - CORRECTED with new names
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Departement)  // Matches renamed property
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.Dept)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Categorie1)  // Matches renamed property
            .WithMany(c => c.Employees)
            .HasForeignKey(e => e.Categorie)
            .OnDelete(DeleteBehavior.Restrict);


        // Planning relationships
        modelBuilder.Entity<Planning>()
            .HasOne(p => p.PlanningType)
            .WithMany(pt => pt.Plannings)
            .HasForeignKey(p => p.Type)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Planning>()
            .HasOne(p => p.Departement)
            .WithMany(d => d.Plannings)
            .HasForeignKey(p => p.Dept)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Planning>()
            .HasOne(p => p.Categorie1)
            .WithMany(c => c.Plannings)
            .HasForeignKey(p => p.Categorie)
            .OnDelete(DeleteBehavior.Restrict);

        // PlanningEmp (junction table)
        modelBuilder.Entity<PlanningEmp>()
            .HasKey(pe => pe.IdPe);

        modelBuilder.Entity<PlanningEmp>()
            .HasOne(pe => pe.Planning)
            .WithMany(p => p.PlanningEmps)
            .HasForeignKey(pe => pe.IdP);

        modelBuilder.Entity<PlanningEmp>()
            .HasOne(pe => pe.Employee)
            .WithMany(e => e.PlanningEmps)
            .HasForeignKey(pe => pe.Mat);

        // Approbation relationships
        modelBuilder.Entity<Approbation>()
            .HasKey(a => a.IdA);

        modelBuilder.Entity<Approbation>()
            .HasOne(a => a.Departement)
            .WithMany(d => d.Approbations)
            .HasForeignKey(a => a.Dept)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Approbation>()
            .HasOne(a => a.Utilisateur1)
            .WithMany(u => u.Approbations)
            .HasForeignKey(a => a.Utilisateur)
            .OnDelete(DeleteBehavior.Restrict);

        // ApprobationHistorique
        modelBuilder.Entity<ApprobationHistorique>()
            .HasKey(ah => ah.IdAh);

        modelBuilder.Entity<ApprobationHistorique>()
            .HasOne(ah => ah.Planning)
            .WithMany(p => p.ApprobationHistoriques)
            .HasForeignKey(ah => ah.IdP)
            .OnDelete(DeleteBehavior.Restrict);

        // UtilisateurAccess
        modelBuilder.Entity<UtilisateurAcce>()
            .HasKey(ua => ua.IdAu);

        modelBuilder.Entity<UtilisateurAcce>()
            .HasOne(ua => ua.Utilisateur1)
            .WithMany(u => u.UtilisateurAcces)
            .HasForeignKey(ua => ua.Utilisateur)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UtilisateurAcce>()
            .HasOne(ua => ua.Acce)
            .WithMany(a => a.UtilisateurAcces)
            .HasForeignKey(ua => ua.Acces)
            .OnDelete(DeleteBehavior.Restrict);

        // Rapport
        modelBuilder.Entity<Rapport>().HasKey(r => r.Idr);
    }
}
