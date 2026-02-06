using System.Linq;

namespace Mediator.CbiRest.GetBankBajeList
{
    public static class CommonHelper
    {
        public static string CheckValue(this string prop)
        {
            var emptyExps = new[] { "-", "null" };
            return (string.IsNullOrWhiteSpace(prop) || emptyExps.Contains(prop.ToLower())) ? string.Empty : prop.Trim();
        }
    }
}
