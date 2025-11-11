using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using projetPanier.Services;

namespace projetPanier.Pages
{
    public class PanierModel : PageModel
    {
        private readonly PanierService _panierService;

        public PanierModel(PanierService panierService)
        {
            _panierService = panierService;
        }

        public List<projetPanier.Models.Produit> Produits { get; set; } = new();

        // Chargement initial
        public void OnGet()
        {
            Produits = _panierService.ObtenirProduits();
        }

        // Bouton +
        public IActionResult OnPostAugmenter(int id)
        {
            var produit = _panierService.ObtenirProduits().FirstOrDefault(p => p.Id == id);
            if (produit != null)
            {
                _panierService.AjouterProduit(produit, 1);
            }
            return RedirectToPage();
        }

        // Bouton -
        public IActionResult OnPostDiminuer(int id)
        {
            _panierService.SupprimerProduit(id, 1);
            return RedirectToPage();
        }

        // Bouton Supprimer
        public IActionResult OnPostSupprimer(int id)
        {
            var produit = _panierService.ObtenirProduits().FirstOrDefault(p => p.Id == id);
            if (produit != null)
            {
                _panierService.SupprimerProduit(id, produit.Quantite);
            }
            return RedirectToPage();
        }

        // Bouton Vider
        public IActionResult OnPostVider()
        {
            _panierService.ViderPanier();
            return RedirectToPage();
        }
    }
}