using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP_Emp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Acces",
                columns: table => new
                {
                    Acces = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acces", x => x.Acces);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Categorie = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Categorie);
                });

            migrationBuilder.CreateTable(
                name: "Departements",
                columns: table => new
                {
                    Dept = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TargetHs = table.Column<int>(type: "int", nullable: true),
                    TargetChomage = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departements", x => x.Dept);
                });

            migrationBuilder.CreateTable(
                name: "PlanningTypes",
                columns: table => new
                {
                    Type = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanningTypes", x => x.Type);
                });

            migrationBuilder.CreateTable(
                name: "Rapports",
                columns: table => new
                {
                    Idr = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rapports", x => x.Idr);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Utilisateur = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MotdePasse = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Utilisateur);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Mat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateEmb = table.Column<DateOnly>(type: "date", nullable: true),
                    Dept = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Sh = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: true),
                    TotalHs = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalChomage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Categorie = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Mat);
                    table.ForeignKey(
                        name: "FK_Employees_Categories_Categorie",
                        column: x => x.Categorie,
                        principalTable: "Categories",
                        principalColumn: "Categorie",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Employees_Departements_Dept",
                        column: x => x.Dept,
                        principalTable: "Departements",
                        principalColumn: "Dept",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Plannings",
                columns: table => new
                {
                    IdP = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateDebut = table.Column<DateOnly>(type: "date", nullable: true),
                    DateFin = table.Column<DateOnly>(type: "date", nullable: true),
                    HeureDebut = table.Column<TimeOnly>(type: "time", nullable: true),
                    HeureFin = table.Column<TimeOnly>(type: "time", nullable: true),
                    NbHeure = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Pourcentage = table.Column<int>(type: "int", nullable: true),
                    Motif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Dept = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    NbEmp = table.Column<int>(type: "int", nullable: true),
                    TotalHr = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Prevision = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NiveauApproval = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Confirme = table.Column<bool>(type: "bit", nullable: true),
                    Categorie = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Demandeur = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plannings", x => x.IdP);
                    table.ForeignKey(
                        name: "FK_Plannings_Categories_Categorie",
                        column: x => x.Categorie,
                        principalTable: "Categories",
                        principalColumn: "Categorie",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plannings_Departements_Dept",
                        column: x => x.Dept,
                        principalTable: "Departements",
                        principalColumn: "Dept",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plannings_PlanningTypes_Type",
                        column: x => x.Type,
                        principalTable: "PlanningTypes",
                        principalColumn: "Type",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Approbations",
                columns: table => new
                {
                    IdA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dept = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Utilisateur = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Niveau = table.Column<int>(type: "int", nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approbations", x => x.IdA);
                    table.ForeignKey(
                        name: "FK_Approbations_Departements_Dept",
                        column: x => x.Dept,
                        principalTable: "Departements",
                        principalColumn: "Dept",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Approbations_Utilisateurs_Utilisateur",
                        column: x => x.Utilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "Utilisateur",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UtilisateurAcces",
                columns: table => new
                {
                    IdAu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Utilisateur = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Acces = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtilisateurAcces", x => x.IdAu);
                    table.ForeignKey(
                        name: "FK_UtilisateurAcces_Acces_Acces",
                        column: x => x.Acces,
                        principalTable: "Acces",
                        principalColumn: "Acces",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UtilisateurAcces_Utilisateurs_Utilisateur",
                        column: x => x.Utilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "Utilisateur",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApprobationHistoriques",
                columns: table => new
                {
                    IdAh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdP = table.Column<int>(type: "int", nullable: true),
                    Niveau = table.Column<int>(type: "int", nullable: true),
                    Approbateur = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Approuve = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprobationHistoriques", x => x.IdAh);
                    table.ForeignKey(
                        name: "FK_ApprobationHistoriques_Plannings_IdP",
                        column: x => x.IdP,
                        principalTable: "Plannings",
                        principalColumn: "IdP",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlanningEmps",
                columns: table => new
                {
                    IdPe = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Mat = table.Column<int>(type: "int", nullable: true),
                    IdP = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanningEmps", x => x.IdPe);
                    table.ForeignKey(
                        name: "FK_PlanningEmps_Employees_Mat",
                        column: x => x.Mat,
                        principalTable: "Employees",
                        principalColumn: "Mat");
                    table.ForeignKey(
                        name: "FK_PlanningEmps_Plannings_IdP",
                        column: x => x.IdP,
                        principalTable: "Plannings",
                        principalColumn: "IdP");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprobationHistoriques_IdP",
                table: "ApprobationHistoriques",
                column: "IdP");

            migrationBuilder.CreateIndex(
                name: "IX_Approbations_Dept",
                table: "Approbations",
                column: "Dept");

            migrationBuilder.CreateIndex(
                name: "IX_Approbations_Utilisateur",
                table: "Approbations",
                column: "Utilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Categorie",
                table: "Employees",
                column: "Categorie");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Dept",
                table: "Employees",
                column: "Dept");

            migrationBuilder.CreateIndex(
                name: "IX_PlanningEmps_IdP",
                table: "PlanningEmps",
                column: "IdP");

            migrationBuilder.CreateIndex(
                name: "IX_PlanningEmps_Mat",
                table: "PlanningEmps",
                column: "Mat");

            migrationBuilder.CreateIndex(
                name: "IX_Plannings_Categorie",
                table: "Plannings",
                column: "Categorie");

            migrationBuilder.CreateIndex(
                name: "IX_Plannings_Dept",
                table: "Plannings",
                column: "Dept");

            migrationBuilder.CreateIndex(
                name: "IX_Plannings_Type",
                table: "Plannings",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_UtilisateurAcces_Acces",
                table: "UtilisateurAcces",
                column: "Acces");

            migrationBuilder.CreateIndex(
                name: "IX_UtilisateurAcces_Utilisateur",
                table: "UtilisateurAcces",
                column: "Utilisateur");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprobationHistoriques");

            migrationBuilder.DropTable(
                name: "Approbations");

            migrationBuilder.DropTable(
                name: "PlanningEmps");

            migrationBuilder.DropTable(
                name: "Rapports");

            migrationBuilder.DropTable(
                name: "UtilisateurAcces");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Plannings");

            migrationBuilder.DropTable(
                name: "Acces");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Departements");

            migrationBuilder.DropTable(
                name: "PlanningTypes");
        }
    }
}
