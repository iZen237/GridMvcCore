using Grid.Models;
using Microsoft.AspNetCore.Mvc;

namespace Grid.Controllers
{
    public class PersonneController : Controller
    {
        public IActionResult Grille()
        {
            var personnes = new List<Personne>
            {
                new Personne { Nom = "Dupont", Prenom = "Jean", Age = 30 },
                new Personne { Nom = "Martin", Prenom = "Marie", Age = 25 },
                new Personne { Nom = "Dupont", Prenom = "Jean", Age = 30 },
                new Personne { Nom = "Dupont", Prenom = "Jean", Age = 30 },
                new Personne { Nom = "Martin", Prenom = "Marie", Age = 25 },
                new Personne { Nom = "Dupont", Prenom = "Jean", Age = 30 },
                new Personne { Nom = "Martin", Prenom = "Marie", Age = 25 },
                new Personne { Nom = "Dupont", Prenom = "Jean", Age = 30 },
                new Personne { Nom = "Martin", Prenom = "Marie", Age = 25 },
                new Personne { Nom = "Martin", Prenom = "Marie", Age = 25 },
                new Personne { Nom = "Durand", Prenom = "Pierre", Age = 40 }
            };
            return View(personnes);
        }
    }
}
