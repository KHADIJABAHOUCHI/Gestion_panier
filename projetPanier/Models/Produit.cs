namespace projetPanier.Models
{
    public class Produit
    {
        // Identifiant unique du produit (ex: 1, 2, 3...)
        public int Id { get; set; }

        // Nom du produit affiché à l'utilisateur
        public string Nom { get; set; } = string.Empty;

        // Prix unitaire en MAD
        public decimal Prix { get; set; }

        // Quantité dans le panier (défaut = 1 quand on ajoute)
        public int Quantite { get; set; } = 1;

        // Chemin vers l'image du produit (ex: "/images/sac.jpg")
        public string Image { get; set; } = string.Empty;
    }
}