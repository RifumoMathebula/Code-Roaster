using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Code_Roaster
{
    public class MagicNumberRule : IRoastRule
    {
        public string RuleName => "Magic Number";

        public List<RoastResult> Analyze(string[] lines)
        {
            var results = new List<RoastResult>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (line.StartsWith("//") || line.StartsWith("*") ||
                    line.StartsWith("const") || line.StartsWith("//"))
                    continue;

                var matches = Regex.Matches(line, @"\b(?<!\.)\d+(?!\.\d)(?![\w])\b");

                foreach (Match match in matches)
                {
                    int number;
                    if (int.TryParse(match.Value, out number))
                    {
                        if (number != 0 && number != 1)
                        {
                            results.Add(new RoastResult
                            {
                                LineNumber = i + 1,
                                RuleName = RuleName,
                                Severity = "Warning",
                                Message = $"Line {i + 1}: Magic number '{number}' detected. What does {number} mean? Your teammates have no idea and honestly neither will you in 2 weeks.\n   >> Fix: Replace it with a named constant at the top of your class.\n      Instead of: if (age > 18)\n      Write: private const int LegalAge = 18; then use if (age > LegalAge)\n      This makes your code self-documenting and easier to change later."
                            });
                            break;
                        }
                    }
                }
            }

            return results;
        }
    }
}