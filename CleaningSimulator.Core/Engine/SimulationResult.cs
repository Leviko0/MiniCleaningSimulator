using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleaningSimulator.Core.Engine;

public sealed record StepResult(
    string Name,
    double DurationMinutes,
    double WaterLiters,
    double ChemicalLitersEquivalent,
    double TemperatureC
);

public sealed class SimulationResult
{
    public string ProgramName { get; init; } = "";
    public IReadOnlyList<StepResult> Steps { get; init; } = Array.Empty<StepResult>();

    public double TotalMinutes => Steps.Sum(s => s.DurationMinutes);
    public double TotalWaterLiters => Steps.Sum(s => s.WaterLiters);
    public double TotalChemicalLitersEquivalent => Steps.Sum(s => s.ChemicalLitersEquivalent);
    public double AvgTemperatureC => TotalMinutes <= 0 ? 0 : Steps.Sum(s => s.TemperatureC * s.DurationMinutes) / TotalMinutes;

}