using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.EditCalendar.Helpers
{
    internal static class ExtenstionMethods
    {
        internal static bool HasIllegalCharacters(this string property, string illegalCharacters)
        {
            if (string.IsNullOrWhiteSpace(illegalCharacters))
                return false;

            List<string> characters = illegalCharacters.Select(c => c.ToString()).ToList();
            return characters.Any(property.ToSafeString().Contains);
        }
    }
}
