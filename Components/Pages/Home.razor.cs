using Vasek.Models; // Animal, Fish, Birds, Mammal

namespace Vasek.Components.Pages
{
    public partial class Home
    {
        // Data pro tabulku
        protected List<Animal> Items { get; set; } = new();

        // Vstupy
        protected AnimalKind SelectedKind { get; set; } = AnimalKind.Mammal;
        protected string Name { get; set; } = string.Empty;
        protected decimal Price { get; set; } = 0m;
        protected int TotalPerPiece { get; set; } = 1;
        protected string MaxSize { get; set; } = string.Empty;
        protected string Difficulty { get; set; } = "Lehká";
        protected string SpecificsCsv { get; set; } = string.Empty;

        // Statistiky
        protected decimal SumTotal { get; set; } = 0m;
        protected decimal MinPrice { get; set; } = 0m;
        protected decimal AvgPrice { get; set; } = 0m;
        protected decimal MaxPrice { get; set; } = 0m;

        // Přidání podle vyplněných polí (form nebo bindy)
        protected void Add()
        {
            var specifics = ParseSpecifics(SpecificsCsv);
            var animal = CreateByKind(SelectedKind);

            // vyplní společné vlastnosti a předá specifics potomkovi (Fish/Birds/Mammal)
            animal.AddAnimal(Name, Price, TotalPerPiece, MaxSize, Difficulty, specifics); // volá ApplySpecifics u potomka. :contentReference[oaicite:1]{index=1}

            Items.Add(animal);
            Recompute();
            Reset();
            StateHasChanged();
            Console.WriteLine("ADD CLICK");
        }

        // Rychlé přidání (bez formuláře): jen vybereš typ a klikneš
        protected void QuickAdd()
        {
            var animal = CreateByKind(SelectedKind);

            var defaults = SelectedKind switch
            {
                AnimalKind.Fish => new[] { "30 l" },        // → Tank ve Fish. :contentReference[oaicite:2]{index=2}
                AnimalKind.Birds => new[] { "Psittacidae" }, // → Family u Birds. :contentReference[oaicite:3]{index=3}
                AnimalKind.Mammal => new[] { "Směs semen" },  // → Food u Mammal. :contentReference[oaicite:4]{index=4}
                _ => Array.Empty<string>()
            };

            /*
            string[] defaults;
            switch (SelectedKind)
            {
                case AnimalKind.Fish:
                    defaults = new[] { "30 l" };        // → Tank ve Fish
                    break;

                case AnimalKind.Birds:
                    defaults = new[] { "Psittacidae" }; // → Family u Birds
                    break;

                case AnimalKind.Mammal:
                    defaults = new[] { "Směs semen" };  // → Food u Mammal
                    break;

                default:
                    defaults = Array.Empty<string>();
                    break;
            }
        */

            animal.AddAnimal(SelectedKind.ToString(), 1m, 1, "-", "Lehká", defaults);

            Items.Add(animal);
            Recompute();
            StateHasChanged(); // nechávám SelectedKind, ať můžeš klikat víckrát
            Console.WriteLine("ADD CLICK");
        }

        protected void Remove(Animal a)
        {
            if (a is null) return;
            Items.Remove(a);
            Recompute();
            StateHasChanged();
            Console.WriteLine("ADD CLICK");
        }

        // ——— interní metody (pořád metody třídy) ———

        protected Animal CreateByKind(AnimalKind kind)
            => kind switch
            {
                AnimalKind.Birds  => new Birds(),  // má Family + Specification/Color/Type. :contentReference[oaicite:5]{index=5}
                AnimalKind.Mammal => new Mammal(), // má Food   + Specification/Color/Type. :contentReference[oaicite:6]{index=6}
                _                 => new Fish(),   // má Tank   + Specification/Color/Type. :contentReference[oaicite:7]{index=7}
            };

        protected static IEnumerable<string> ParseSpecifics(string csv)
        {
            if (string.IsNullOrWhiteSpace(csv)) return Array.Empty<string>();
            return csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(s => s.Trim())
                      .Where(s => s.Length > 0);
        }

        protected void Recompute()
        {
            if (Items.Count == 0)
            {
                SumTotal = MinPrice = AvgPrice = MaxPrice = 0m;
                return;
            }

            SumTotal = Items.Sum(i => i.TotalPrice); // Price * TotalPerPiece. :contentReference[oaicite:8]{index=8}
            MinPrice = Items.Min(i => i.Price);
            AvgPrice = Items.Average(i => i.Price);
            MaxPrice = Items.Max(i => i.Price);
        }

        protected void Reset()
        {
            Name = string.Empty;
            Price = 0m;
            TotalPerPiece = 1;
            MaxSize = string.Empty;
            Difficulty = "Lehká";
            SpecificsCsv = string.Empty;
        }

        // volitelné: test, jasný důkaz, že render běží
        //protected override void OnInitialized()
        //{
        //    Items.Add(new Fish { Name = "Test", Price = 1, TotalPerPiece = 1, MaxSize = "-", Difficulty = "Střední" });
        //    Recompute();
        //}

        // enum pro výběr typu
        protected enum AnimalKind { Fish, Birds, Mammal }
    }
}
