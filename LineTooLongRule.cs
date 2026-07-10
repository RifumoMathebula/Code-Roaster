using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Roaster
{
    public class LineTooLongRule : IRoastRule
    {
        public string RuleName => "Line Too Long";

        public List<RoastResult> Analyze(string[] lines)
        {
            var results = new List<RoastResult>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Length > 120)
                {
                    results.Add(new RoastResult
                    {
                        LineNumber = i + 1,
                        RuleName = RuleName,
                        Severity = "Info",
                        Message = $"Line {i + 1}: This line is {line.Length} characters long. Are you trying to break the screen? Nobody wants to scroll horizontally to read code.\n   >> Fix: Break it into multiple lines. In C# you can split long method chains like this:\n      Instead of: var result = someObject.MethodOne().MethodTwo().MethodThree();\n      Write:\n      var result = someObject\n          .MethodOne()\n          .MethodTwo()\n          .MethodThree();"
                    });
                }
            }

            return results;
        }
    }
}