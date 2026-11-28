using Spectre.Console;

using Menu;
namespace Menu;


public class Dish 
{ 
    // Étape 1 : ajoutez 3 propriétés { get; private set; } 
    // - Name (string) 
    // - Price (decimal) 
    // - Available (bool) 
    
    // Étape 2 : ajoutez un constructeur Dish(name, price, available) 
    
    // Étape 3 : ajoutez une méthode Describe() qui retourne un string 
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public bool Available { get; private set; }

    public Dish(string name, decimal price, bool available)
    {
        Name = name;
        Price = price;
        Available = available;
    }

    public string Describe()
    {
        var status = Available ? "Disponible" : "Indisponible";
        return $"Nom du plat: {Name}, Prix: {Price}, Disponibilité: {status}";
    }
} 
// Étape 4 : dans Classprogram.cs, créez 2 objets Dish et affichez leur description
