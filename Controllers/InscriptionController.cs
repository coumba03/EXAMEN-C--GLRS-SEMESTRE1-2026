using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestEtudiant.Data;
using GestEtudiant.Models;

namespace GestEtudiant.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .ToListAsync();
            return View(inscriptions);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Etudiants = new SelectList(await _context.Etudiants.ToListAsync(), "Id", "Nom");
            ViewBag.Classes = new SelectList(await _context.Classes.ToListAsync(), "Id", "Libelle");
            ViewBag.AnneesScolaires = new SelectList(await _context.AnneesScolaires.ToListAsync(), "Id", "Libelle");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Inscription inscription)
        {
            inscription.DateInscription = DateTime.Now;
            _context.Inscriptions.Add(inscription);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ListeParClasse(int classeId)
        {
            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .Where(i => i.ClasseId == classeId)
                .ToListAsync();
            
            ViewBag.Classes = new SelectList(await _context.Classes.ToListAsync(), "Id", "Libelle", classeId);
            return View(inscriptions);
        }
    }
}