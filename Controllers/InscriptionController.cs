using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using examen.Models;

namespace examen.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly ScolariteContext _context;
        // Nombre d'éléments par page
        private const int PageSize = 5; 

        public InscriptionController(ScolariteContext context) {
            _context = context;
        }

        // GET: Inscription/Create
        public IActionResult Create() {
            ViewBag.Etudiants = new SelectList(_context.Etudiants, "Matricule", "Nom");
            ViewBag.Classes = new SelectList(_context.Classes, "Code", "Libelle");
            // Seules les années avec l'état 'EnCours' sont proposées
            ViewBag.Annees = new SelectList(_context.AnneesScolaires.Where(a => a.Etat == EtatAnnee.EnCours), "Code", "Libelle");
            return View();
        }

        // POST: Inscription/Create
        [HttpPost]
        public async Task<IActionResult> Create(Inscription ins) {
            if (ModelState.IsValid) {
                _context.Inscriptions.Add(ins);
                await _context.SaveChangesAsync();
                return RedirectToAction("ListByClasse", new { codeClasse = ins.ClasseCode });
            }
            return View(ins);
        }

        // GET: Inscription/ListByClasse
        public async Task<IActionResult> ListByClasse(string codeClasse, int page = 1) {
            // Requête de base incluant les relations Etudiant et Classe
            var query = _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .OrderByDescending(i => i.Date) // Les plus récents en premier
                .AsQueryable();

            // Filtrage par classe si sélectionnée
            if (!string.IsNullOrEmpty(codeClasse)) {
                query = query.Where(i => i.ClasseCode == codeClasse);
            }

            // Calcul de la pagination
            int totalItems = await query.CountAsync();
            var list = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            // Données pour la vue
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
            ViewBag.SelectedClasse = codeClasse;
            ViewBag.Classes = new SelectList(_context.Classes, "Code", "Libelle");

            return View(list);
        }
    }
}