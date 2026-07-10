using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Roaster
{
    public interface IRoastRule
    {
        string RuleName { get; }
        List<RoastResult> Analyze(string[] lines);
    }
}