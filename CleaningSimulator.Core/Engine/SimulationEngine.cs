using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using CleaningSimulator.Core.Domain;

namespace CleaningSimulator.Core.Engine;

public sealed class SimulationEngine
{
    public SimulationResult Run(CleaningProgram program)
    {
        Validate(program);

        var StepResults = program.Steps.Select(step =>
        {
            var water = step.FlowLitersPerMinute * step.DurationMinutes;

            var chemicalEq = water * (step.ChemicalConcentrationPercent / 100.0);

            return new StepResult(
                step.Name,
                step.DurationMinutes,
                WaterLiters: Math.Round(water, 2),
                ChemicalLitersEquivalent: Math.Round(chemicalEq, 2),
                TemperatureC: step.TemperatureC
                );
        }

        ).ToList();

        return new SimulationResult
        {
            ProgramName = program.Name,
            Steps = StepResults
        };
    }

    private static void Validate(CleaningProgram program)
    {
        foreach(var s in program.Steps)
        {
            if (s.DurationMinutes <= 0) throw new ArgumentException("Duration must be greater than 0");
            if (s.FlowLitersPerMinute < 0) throw new ArgumentException("Flow must be greater or equal than 0");
            if (s.ChemicalConcentrationPercent is < 0 or > 100) throw new ArgumentException("Chemical concentration must be between 0 and 100");
        }
    }
}


