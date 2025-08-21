namespace Vasek.Models;

public class Mammal : Animal
{
    public List<string> Food { get; set; } = new();
    public override string Type => "Savec";
    public override string Color => "bg-warning bg-gradient";
    public override string Specification => $"Krmení: {string.Join(", ", Food)}";

    protected override void ApplySpecifics(IEnumerable<string> specifics)
    {
        Food.Clear();
        Food.AddRange(specifics ?? Array.Empty<string>());
    }

    public override string Inf() => base.Inf() + $" (Nádrží: {Food.Count})";
}