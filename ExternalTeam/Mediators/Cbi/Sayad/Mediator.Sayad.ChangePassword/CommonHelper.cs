using System;
using System.Security.Cryptography;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Sayad.ChangePassword
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
        public static string ComputePassword()
        {
            var password = new StringBuilder();
            var random = new Random();
            var byteInt = new byte[4];

            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(byteInt);

            password.Append(Guid.NewGuid().ToString().Substring(0, 6));
            password.Append(GenerateRandomChars());
            password.Append(BitConverter.ToInt32(byteInt, 0));
            password.Append(GenerateRandomChars());
            password.Append((char)random.Next('A', 'Z'));
            password.Append((char)random.Next('A', 'Z'));
            password.Append((char)random.Next('a', 'z'));
            password.Append((char)random.Next('a', 'z'));
            password.Append(GenerateRandomChars());

            return password.ToSafeString();
        }

        private static string GenerateRandomChars()
        {
            var expectedCharacters = new char[] { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '_', '-', '+', '=', '{', '}' };
            var resultChars = new StringBuilder();
            var rndNumber = new Random();

            //0-15 as length of expectedCharacters
            for (var i = 0; i < 2; i++)
                resultChars.Append(expectedCharacters[rndNumber.Next(0, 15)]);

            return resultChars.ToString();
        }
    }
}
