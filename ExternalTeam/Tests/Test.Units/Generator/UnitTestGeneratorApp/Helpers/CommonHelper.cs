using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestGenerator.Helpers
{
    public static class CommonHelper
    {
        public static string ConvertToSimple(string name)
        {
            switch (name)
            {
                case "String":
                    return "string";
                case "Int64":
                    return "long";
                case "Boolean":
                    return "bool";
                case "Int32":
                    return "int";
                case "UInt64":
                    return "ulong";
                case "Decimal":
                    return "decimal";
                default:
                    return name;
            }
        }
    }
}
