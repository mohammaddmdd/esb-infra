using System;

namespace Mediator.Ex.BusinessAccount.Proxy.Extensions
{
    public static class ExtensionMethods
    {        
        public static bool IsPodIban(this string iban, string podIbanPattern)
        {
            return iban.Replace("IR", "", StringComparison.OrdinalIgnoreCase).Substring(2, 8) == podIbanPattern;
        }
    }
}
