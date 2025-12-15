namespace P8_IT330.Models;

// Modèle pour représenter une carte de statistique
public class StatCard
{
    // Titre de la carte (ex: "Revenus Totaux")
    public string Title { get; set; } = string.Empty;
    
    // Valeur à afficher (ex: "45 678 FCFA")
    public string Value { get; set; } = string.Empty;
    
    // Variation en pourcentage (peut être positive ou négative)
    public double Percentage { get; set; }
    
    // Indique si la variation est positive (pour le style)
    public bool IsPositive { get; set; }
    
    // Classe CSS pour l'icône
    public string IconClass { get; set; } = string.Empty;
    
    // Couleur de l'icône
    public string IconColor { get; set; } = string.Empty;
}
