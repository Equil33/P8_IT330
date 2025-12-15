namespace P8_IT330.Models;

// Modèle pour représenter une activité récente
public class RecentActivity
{
    // Type d'activité (ex: "Nouvelle commande")
    public string Type { get; set; } = string.Empty;
    
    // Description de l'activité (ex: "Commande #3421 de 150000 F")
    public string Description { get; set; } = string.Empty;
    
    // Temps écoulé depuis l'activité (ex: "Il y a 5min")
    public string TimeAgo { get; set; } = string.Empty;
}
