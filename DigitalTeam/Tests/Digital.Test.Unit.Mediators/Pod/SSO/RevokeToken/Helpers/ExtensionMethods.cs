using System;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Helpers
{
    public static class ExtensionMethods
    {
        public static string Base64Encode(this string plainText)
        {
            try
            {
                var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
                plainText = Convert.ToBase64String(plainTextBytes);
            }
            catch (Exception)
            {
                throw;
            }
            return plainText;
        }
    }
}
