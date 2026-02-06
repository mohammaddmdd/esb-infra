using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Enums;

namespace Test.Unit.Shared.Models
{
    public class Conflict
    {
        public string KeyName { get; set; }
        public ConflictType ConflictType { get; set; }
        public object ActualValue { get; set; }
        public object ExpectedValue { get; set; }
    }
}
