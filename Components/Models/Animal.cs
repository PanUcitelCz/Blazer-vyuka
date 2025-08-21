namespace Vasek.Models;

public abstract class Animal
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int TotalPerPiece { get; set; }
    public string MaxSize { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;

    public decimal TotalPrice => Price * TotalPerPiece;

    public abstract string Type { get; }
    public abstract string Specification { get; }
    public abstract string Color { get; }

    public virtual string Inf() =>
        $"{Type}, Název {Name}, Cena {Price:C2}, Skladem {TotalPerPiece}, " +
        $"Celkem cena {TotalPrice:C2}, Max. vel. {MaxSize}, Obtížnost {Difficulty}, " +
        $"Specifikace {Specification}";

    // ✅ Jediná veřejná metoda pro vytvoření/naplnění záznamu
    public void AddAnimal(string name, decimal price, int totalPerPiece, string maxSize, string difficulty, IEnumerable<string> specifics)
    {
        Name = name;
        Price = price;
        TotalPerPiece = totalPerPiece;
        MaxSize = maxSize;
        Difficulty = difficulty;

        ApplySpecifics(specifics); // háček pro potomky
    }



    // 👇 Potomek definuje, co se "specifics" stane
    protected abstract void ApplySpecifics(IEnumerable<string> specifics);
}
