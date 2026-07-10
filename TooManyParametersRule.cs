using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Roaster
{
    public class TooManyParametersRule : IRoastRule
    {
        public string RuleName => "Too Many Parameters";

        public List<RoastResult> Analyze(string[] lines)
        {
            var results = new List<RoastResult>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (line.Contains("(") && line.Contains(")") &&
                    !line.StartsWith("//") &&
                    !line.StartsWith("if") &&
                    !line.StartsWith("while") &&
                    !line.StartsWith("for"))
                {
                    int start = line.IndexOf('(');
                    int end = line.IndexOf(')');

                    if (end > start)
                    {
                        string paramSection = line.Substring(start + 1, end - start - 1).Trim();

                        if (!string.IsNullOrWhiteSpace(paramSection))
                        {
                            int paramCount = paramSection.Split(',').Length;

                            if (paramCount > 3)
                            {
                                results.Add(new RoastResult
                                {
                                    LineNumber = i + 1,
                                    RuleName = RuleName,
                                    Severity = "Warning",
                                    Message = $"This method has {paramCount} parameters. That's too many! Nobody wants to call a method with {paramCount} arguments.\n   >> Fix: Group related parameters into a class or object. For example instead of passing (string name, int age, string email, string phone) create a Person class and pass that instead."
                                });
                            }
                        }
                    }
                }
            }

            return results;
        }
    }
}