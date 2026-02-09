using CleaningSimulator.Core.Domain;
using CleaningSimulator.Core.Engine;

var presets = new List<CleaningProgram>
{
    new("Standard", new[]
    {
        new CleaningStep("Pre-Rinse", 5, 25, 120, 0),
        new CleaningStep("Caustic Wash", 10, 70, 80, 2.0),
        new CleaningStep("Rinse", 5, 25, 120, 0),
        new CleaningStep("Disinfection", 8, 60, 70, 1.0),
        new CleaningStep("Final Rinse", 4, 25, 120, 0),
    }),
    new("Eco", new[]
    {
        new CleaningStep("Pre-Rinse", 4, 25, 90, 0),
        new CleaningStep("Caustic Wash", 8, 68, 60, 1.5),
        new CleaningStep("Rinse", 4, 25, 90, 0),
        new CleaningStep("Final Rinse", 3, 25, 90, 0),
    }),
    new("Intensive", new[]
    {
        new CleaningStep("Pre-Rinse", 6, 30, 140, 0),
        new CleaningStep("Caustic Wash", 14, 75, 90, 2.5),
        new CleaningStep("Rinse", 6, 30, 140, 0),
        new CleaningStep("Disinfection", 10, 65, 80, 1.2),
        new CleaningStep("Final Rinse", 5, 25, 140, 0),
    }),
};

Console.WriteLine("Cleaning Cycle Simulator");
Console.WriteLine("----------");
for (int i = 0; i < presets.Count; i++)
{
    Console.WriteLine($"{i + 1}. {presets[i].Name}");
}

Console.WriteLine("----------");
Console.WriteLine("Select program: ");
var input = Console.ReadLine();
if(!int.TryParse(input, out var choice) || choice < 1 || choice > presets.Count)
{
    Console.WriteLine("Invalid choice");
}

var program = presets[choice - 1];
var engine = new SimulationEngine();
var result = engine.Run(program);

Console.WriteLine($"\nProgram: {result.ProgramName}");
Console.WriteLine($"Total time: {result.TotalMinutes:0.##} min");
Console.WriteLine($"Total water: {result.TotalWaterLiters:0.##} L");
Console.WriteLine($"Total chemical (equiv.): {result.TotalChemicalLitersEquivalent:0.##} L");
Console.WriteLine($"Avg temperature: {result.AvgTemperatureC:0.##} °C\n");

foreach (var s in result.Steps)
{
    Console.WriteLine($"- {s.Name}: {s.DurationMinutes} min, {s.WaterLiters} L, chem eq {s.ChemicalLitersEquivalent} L, {s.TemperatureC} °C");
}



