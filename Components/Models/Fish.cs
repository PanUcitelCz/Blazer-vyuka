namespace Vasek.Models;

public class Fish : Animal
{
    public List<string> Tank { get; set; } = new();

    public override string Type => "Rybička";
    public override string Color => "bg-primary";
    public override string Specification => $"Nádrž: {string.Join(", ", Tank)}";

    protected override void ApplySpecifics(IEnumerable<string> specifics)
    {
        Tank.Clear();
        Tank.AddRange(specifics ?? Array.Empty<string>());
    }

    public override string Inf() => base.Inf() + $" (Nádrží: {Tank.Count})";
}
