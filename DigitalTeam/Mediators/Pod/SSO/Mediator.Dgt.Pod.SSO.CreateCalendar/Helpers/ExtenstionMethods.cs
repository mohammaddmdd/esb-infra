using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.CreateCalendar.Helpers
{
    internal static class ExtenstionMethods
    {
        internal static bool HasInvalidCharacters(this string propertyValue, string invalidCharacters)
        {
            if (string.IsNullOrWhiteSpace(invalidCharacters))
                return false;

            var characters = invalidCharacters.ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (characters.Any(propertyValue.ToSafeString().Contains))
                return true;
            else
                return false;
        }
    }
}