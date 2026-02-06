using System;
using System.Collections.Generic;

namespace Mediator.Proxy.Kafka.Models
{
    public class HeaderKeyComparer : IEqualityComparer<string>
    {
        public bool Equals(string x, string y) => x.Equals(y, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode(string obj) => obj.GetHashCode();
    }
}
