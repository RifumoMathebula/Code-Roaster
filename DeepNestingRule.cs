using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Roaster
{
    public class DeepNestingRule : IRoastRule
    {
        public string RuleName => "Deep Nesting";

        public List<RoastResult> Analyze(string[] lines)
        {
            var results = new List<RoastResult>();
            int depth = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                depth += line.Count(c => c == '{');
                depth -= line.Count(c => c == '}');

                if (depth >= 4)
                {
                    results.Add(new RoastResult
                    {
                        LineNumber = i + 1,
                        RuleName = RuleName,
                        Severity = "Error",
                        Message = $"Line {i + 1}: Nesting depth of {depth} detected. This is starting to look like a pyramid scheme. Your future self will hate you for this.\n   >> Fix: Use early returns (guard clauses) to reduce nesting. Instead of:\n      if (condition) {{ do stuff }}\n      Try: if (!condition) return;\n      Also consider extracting deeply nested blocks into their own methods."
                    });
                }
            }

            return results;
        }
    }
}