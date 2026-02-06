using System;
using System.Security.Cryptography;

namespace ServiceBus.ApiGateway.Core.Business.TokenCryptography
{
    public class Sha256UsingRsa : IJwsAlgorithm
    {
        public string HashMethod;
        public Sha256UsingRsa(string hashMethod)
        {
            this.HashMethod = hashMethod;
        }
        public byte[] Sign(byte[] securedInput, object key)
        {

            throw new NotImplementedException();
            //    if (key is RSAParameters)
            //    {

            //        using (var rsa = new RSACryptoServiceProvider())
            //        {
            //            rsa.ImportParameters((RSAParameters)key);
            //            return rsa.SignData(securedInput, AlgorithmName(), RSASignaturePadding.Pkcs1);
            //        }
            //    }
            //    else
            //        throw new ArgumentException("Invalid Key Type");
        }

        public bool Verify(byte[] signature, byte[] securedInput, object key)
        {
            if (key is RSAParameters)
            {

                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.ImportParameters((RSAParameters)key);
                    return rsa.VerifyData(securedInput, AlgorithmName(), signature);
                }
            }
            else
            {
                throw new ArgumentException("Invalid Key Type");
            }
        }

        private HashAlgorithm AlgorithmName()
        {
            if ("SHA256".Equals(HashMethod))
            {
                return new SHA256CryptoServiceProvider();
            }

            if ("SHA384".Equals(HashMethod))
            {
                return new SHA384CryptoServiceProvider();
            }

            if ("SHA512".Equals(HashMethod))
            {
                return new SHA512CryptoServiceProvider();
            }

            if ("SHA1".Equals(HashMethod))
            {
                return new SHA1CryptoServiceProvider();
            }

            throw new ArgumentException("Unsupported hashing algorithm: '{0}'", HashMethod);
        }


    }

}
