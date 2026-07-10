using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Roaster
{
    public class RoastEngine
    {
        private readonly List<IRoastRule> _rules;

        public RoastEngine()
        {
            _rules = new List<IRoastRule>
            {
                new MethodTooLongRule(),
                new TooManyParametersRule(),
                new DeepNestingRule(),
                new MagicNumberRule(),
                new LineTooLongRule()
            };
        }

        public List<RoastResult> Analyze(string filePath)
        {
            var results = new List<RoastResult>();

            if (!File.Exists(filePath))
            {
                results.Add(new RoastResult
                {
                    LineNumber = 0,
                    RuleName = "File Not Found",
                    Severity = "Error",
                    Message = $"Could not find file: {filePath}. Did you even write any code?"
                });
                return results;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (var rule in _rules)
            {
                var ruleResults = rule.Analyze(lines);
                results.AddRange(ruleResults);
            }

            return results.OrderBy(r => r.LineNumber).ToList();
        }

        public int CalculateScore(List<RoastResult> results)
        {
            int score = 100;

            foreach (var result in results)
            {
                switch (result.Severity)
                {
                    case "Error":
                        score -= 10;
                        break;
                    case "Warning":
                        score -= 5;
                        break;
                    case "Info":
                        score -= 2;
                        break;
                }
            }

            return Math.Max(0, score);
        }
    }
}