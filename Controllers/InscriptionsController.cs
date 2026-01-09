using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ExamCsharp.Data;
using ExamCsharp.Entities;

namespace ExamCsharp.Controllers {
    public class InscriptionsController : Controller {
        private readonly ApplicationDbContext _context;

        public InscriptionsController(ApplicationDbContext context) => _context = context;

        
        public async Task<IActionResult> Index() {
            var list = await _context.Inscriptions
                .Include(i => i.Etudiant).Include(i => i.Classe).Include(i => i.AnneeScolaire)
                .OrderByDescending(i => i.DateInscription).ToListAsync();
            return View(list);
        }

        
        public IActionResult Create() {
            var anneeEnCours = _context.AnneeScolaires.FirstOrDefault(a => a.Statut == StatutAnnee.EN_COURS);
            if (anneeEnCours == null) return Content("Erreur : Aucune année scolaire active.");

            ViewBag.Etudiants = new SelectList(_context.Etudiants, "Id", "NomComplet");
            ViewBag.Classes = new SelectList(_context.Classes, "Id", "Libelle");
            ViewBag.AnneeLibelle = anneeEnCours.Libelle;
            
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(Inscription ins) {
            var annee = _context.AnneeScolaires.FirstOrDefault(a => a.Statut == StatutAnnee.EN_COURS);
            ins.AnneeScolaireId = annee.Id;
            ins.DateInscription = DateTime.Now;

            _context.Add(ins);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}