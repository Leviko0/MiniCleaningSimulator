using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleaningSimulator.Core.Domain;

public sealed class CleaningProgram
{
    public string Name { get; }
    public IReadOnlyList<CleaningStep> Steps { get; }

    public CleaningProgram(string name, IEnumerable<CleaningStep> steps)
    {
        Name = name.Trim();
        Steps = steps.ToList();
        if (Steps.Count == 0) throw new ArgumentException("Program must have at least one argument");
    }
}

