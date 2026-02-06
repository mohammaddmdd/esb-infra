
using System.Linq;

namespace Mediator.Ex.Sana.CheckPersonRegisteration.Extensions
{
    public static class CommonExtension
    {
        public static bool IsDigit(this string data)
        {
            return data.All(char.IsDigit);
        }
    }
}
