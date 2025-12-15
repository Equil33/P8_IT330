namespace P8_IT330.Models;

// Modèle pour la page de configuration
public class ConfigurationModel
{
    // Période d'analyse
    public string AnalysisPeriod { get; set; } = "7 derniers jours";
    
    // Type de données
    public string DataType { get; set; } = "Toutes les données";
    
    // Préférences de notification
    public bool EnableNotifications { get; set; } = true;
    public bool AutoRefresh { get; set; } = false;
    
    // Apparence
    public string Theme { get; set; } = "Clair";
}
