using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleaningSimulator.Core.Domain;

public sealed record CleaningStep(
    string Name,
    double DurationMinutes,
    double TemperatureC,
    double FlowLitersPerMinute,
    double ChemicalConcentrationPercent
);
