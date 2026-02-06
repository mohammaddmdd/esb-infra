using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulatorConvertor.Models
{
    public class Condition
    {
        public string Place { get; set; }
        public string HeaderName { get; set; }
        public string ComparisonMethod { get; set; }
        public string Value { get; set; }
        public string Operator { get; set; }
        public object Conditions { get; set; }
    }
}
