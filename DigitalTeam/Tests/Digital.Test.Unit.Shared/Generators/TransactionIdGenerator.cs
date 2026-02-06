using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Digital.Test.Unit.Shared.Generators
{
    //public static class  RandomTransactionIdGenerator
    public partial class RandomGenerator
    {
        public static string GenerateTransactionIdFourParts(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                clientId = "C5163";

            string GuId = Guid.NewGuid().ToString().Replace("-", "");
            string timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            timestamp = timestamp.Replace("-", "").Replace(".", "").Replace(":", "").Replace(" ", "");
            string value = $"{clientId}-{GuId}-{timestamp}";
            string valueToSum = $"{clientId}{GuId}{timestamp}";
            byte[] asciiBytes = Encoding.ASCII.GetBytes(valueToSum);
            int Sum = 0;
            for (int i = 0; i < asciiBytes.Count(); i++)
            {
                Sum += asciiBytes[i];
            }
            string TransId = $"{value}-{Sum}";
            return TransId;
        }
        public static string GenerateTransactionIdThreeParts(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                clientId = "C5163";

            string GuId = Guid.NewGuid().ToString().Replace("-", "");
            string value = $"{clientId}-{GuId}";
            string valueToSum = $"{clientId}{GuId}";
            byte[] asciiBytes = Encoding.ASCII.GetBytes(valueToSum);
            int Sum = 0;
            for (int i = 0; i < asciiBytes.Count(); i++)
            {
                Sum += asciiBytes[i];
            }
            string TransId = $"{value}-{Sum}";
            return TransId;
        }

    }
}
