using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Roaster
{
    public class RoastResult
    {
        public int LineNumber { get; set; }
        public string RuleName { get; set; }
        public string Message { get; set; }
        public string Severity { get; set; }
    }
}