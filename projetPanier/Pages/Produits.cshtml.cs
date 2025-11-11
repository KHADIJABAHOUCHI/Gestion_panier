using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using projetPanier.Data;
using projetPanier.Models;
using projetPanier.Services;

namespace projetPanier.Pages
{
    public class ProduitsModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly PanierService _panierService;

        public List<Produit> Produits { get; set; } = new();

        public ProduitsModel(AppDbContext context, PanierService panierService)
        {
            _context = context;
            _panierService = panierService;
        }

        private static List<Produit> produitsTest = new List<Produit>
        {
           new Produit { Id = 1, Nom = "jean", Prix = 5.50m,Image = "/images/jean.jpg" },
           new Produit { Id = 2, Nom = "sac", Prix = 12.00m,Image = "/images/sac.jpg"  },
           new Produit { Id = 3, Nom = "veste", Prix = 150.00m,Image = "/images/veste.jpg"  },
           new Produit { Id = 3, Nom = "sacmain", Prix = 150.00m,Image = "/images/sacmain.jpg"  },
           new Produit { Id = 3, Nom = "jupe", Prix = 150.00m,Image = "/images/jupe.jpg"  },
           new Produit { Id = 3, Nom = "cachecol", Prix = 150.00m,Image = "/images/cachecol.jpg"  }
        };

        public void OnGet()
        {
            Produits = produitsTest;
        }

        public void OnPostAjouter(int id, int quantite)
        {
            var produit = produitsTest.FirstOrDefault(p => p.Id == id);
            if (produit != null)
                _panierService.AjouterProduit(produit, quantite);

            Produits = produitsTest;
        }


    }
}