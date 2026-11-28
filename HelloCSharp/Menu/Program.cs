using Menu;
using Spectre.Console;


var stocks = new Dictionary<string, int>
{ 
    ["Sac à dos"] = 7, 
    ["Carnet"] = 0, 
    ["Stylo"] = 30 
};
stocks["Trousse"] = 50;


var table = new Table()
    .Border(TableBorder.Rounded) 
    .BorderColor(Color.Plum4)
    .Title("[bold yellow]Inventaire des Stocks[/]")
    .AddColumn(new TableColumn("[bold]Produit[/]").LeftAligned())
    .AddColumn(new TableColumn("[bold]Quantité[/]").RightAligned())
    .AddColumn(new TableColumn("[bold]Statut[/]").Centered());

// 2. Ajout des lignes depuis votre dictionnaire
foreach (var (produit, quantite) in stocks)
{
    if (quantite > 10)
    {
        table.AddRow(
            $"[cyan]{produit}[/]",
            $"[bold blue]{quantite}[/]",
            "[bold blue]Stock important[/]"
        );
    }
    else if (quantite > 0)
    {
        table.AddRow(
            $"[cyan]{produit}[/]",
            $"[yellow]{quantite}[/]",
            "[yellow]Stock limité[/]"
        );
    }
    else
    {
        table.AddRow(
            $"[cyan]{produit}[/]",
            $"[bold red]{quantite}[/]",
            "[black on red] Rupture de stock [/]"
        );
    }
}


AnsiConsole.Write(table);

var dishes = new List<Dish>

{
    new Dish("Pizza", 12m, true),
    new Dish("Tiramisu", 6m, false)
};
var dishtable = new Table()
    .Border(TableBorder.Rounded)
    .BorderColor(Color.Plum4)
    .Title("[bold yellow]Inventaire des Stocks[/]");
    dishtable.AddColumn(new TableColumn("[bold magenta]Nom du plat[/]").LeftAligned());
    dishtable.AddColumn(new TableColumn("[bold magenta]Prix[/]").RightAligned());
    dishtable.AddColumn(new TableColumn("[bold magenta]Disponible[/]").Centered());

foreach (var dish in dishes)
{
    if (dish.Available)
    {
        dishtable.AddRow(
            $"[cyan]{dish.Name}[/]",
            $"[green]{dish.Price}[/]",
            $"[bold blue] Disponible :)[/]"
        );
    }
    else
    {
        dishtable.AddRow(
            $"[cyan]{dish.Name}[/]",
            $"[green]{dish.Price}[/]",
            "[black on red] Indisponible [/]"
        );
    }
}
AnsiConsole.Write(dishtable);


