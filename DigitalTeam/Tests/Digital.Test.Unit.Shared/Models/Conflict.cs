using Digital.Test.Unit.Shared.Enums;

namespace Digital.Test.Unit.Shared.Models
{
    public class Conflict
    {
        public string KeyName { get; set; }

        public ConflictType ConflictType { get; set; }

        public object ActualValue { get; set; }

        public object ExpectedValue { get; set; }
    }
}