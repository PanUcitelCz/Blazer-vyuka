namespace Vasek.Models;

public class Birds : Animal
{
    public List<string> Family { get; set; } = new();
    public override string Type => "Papoušek";
    public override string Color => "bg-info bg-gradient";
    public override string Specification => $"Čeleď: {string.Join(", ", Family)}";

    protected override void ApplySpecifics(IEnumerable<string> specifics)
    {
        Family.Clear();
        Family.AddRange(specifics ?? Array.Empty<string>());
    }

    public override string Inf() => base.Inf() + $" (Nádrží: {Family.Count})";
}
