using System;
using System.Security.Cryptography;
using System.Text;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class HashUtil : IHashUtil
    {
        public string GetSHA256Hash(string input)
        {
            using (var hashAlgorithm = new SHA256CryptoServiceProvider())
            {
                byte[] byteValue = Encoding.UTF8.GetBytes(input);
                byte[] byteHash = hashAlgorithm.ComputeHash(byteValue);
                return Convert.ToBase64String(byteHash);
            }
        }
    }
}
