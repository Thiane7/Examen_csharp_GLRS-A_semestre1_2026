using Microsoft.EntityFrameworkCore;
using examen.Models;

var builder = WebApplication.CreateBuilder(args);

// Utilisation de SQLite pour garder les données après l'arrêt du terminal
builder.Services.AddDbContext<ScolariteContext>(options => 
    options.UseSqlite("Data Source=scolarite.db"));

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ScolariteContext>();
    context.Database.EnsureCreated(); // Crée le fichier .db s'il n'existe pas
    
    if (!context.Etudiants.Any()) {
        context.Etudiants.AddRange(
            new Etudiant { Matricule = "ET001", Nom = "Diallo", Prenom = "Moussa" },
            new Etudiant { Matricule = "ET002", Nom = "Sarr", Prenom = "Awa" }
        );
        context.Classes.AddRange(
            new Classe { Code = "L3IAGE", Libelle = "Licence 3 IAGE" },
            new Classe { Code = "L2RI", Libelle = "Licence 2 RI" }
        );
        context.AnneesScolaires.AddRange(
            new AnneeScolaire { Code = "2025", Libelle = "2025-2026", Etat = EtatAnnee.EnCours }
        );
        context.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Inscription}/{action=Create}/{id?}");
app.Run();