using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Roaster
{
    public class MethodTooLongRule : IRoastRule
    {
        public string RuleName => "Method Too Long";

        public List<RoastResult> Analyze(string[] lines)
        {
            var results = new List<RoastResult>();
            int methodStart = -1;
            int braceDepth = 0;
            bool insideMethod = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (line.Contains("void ") || line.Contains("int ") ||
                    line.Contains("string ") || line.Contains("bool ") ||
                    line.Contains("decimal ") || line.Contains("double "))
                {
                    if (line.Contains("(") && line.Contains(")"))
                    {
                        methodStart = i;
                        insideMethod = true;
                        braceDepth = 0;
                    }
                }

                if (insideMethod)
                {
                    braceDepth += line.Count(c => c == '{');
                    braceDepth -= line.Count(c => c == '}');

                    if (braceDepth == 0 && methodStart != -1 && i > methodStart)
                    {
                        int methodLength = i - methodStart;
                        if (methodLength > 20)
                        {
                            results.Add(new RoastResult
                            {
                                LineNumber = methodStart + 1,
                                RuleName = RuleName,
                                Severity = "Warning",
                                Message = $"This method is {methodLength} lines long. Are you writing a novel? Consider breaking it into smaller methods.\n   >> Fix: Extract logic into smaller private methods with descriptive names. A method should do ONE thing only."
                            });
                        }
                        insideMethod = false;
                        methodStart = -1;
                    }
                }
            }

            return results;
        }
    }
}