using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SiaghSignApp.CommonHelper
{
    public static class RSAPKCS
    {
        public static bool Deformat(byte[] data)
        {
            try
            {
                //Create a new instance of RSA.
                using (RSA rsa = RSA.Create())
                {
                    byte[] hash;
                    using (SHA256 sha256 = SHA256.Create())
                    {
                        hash = sha256.ComputeHash(data);
                    }

                    //Create an RSASignatureFormatter object and pass it the 
                    //RSA instance to transfer the key information.
                    RSAPKCS1SignatureFormatter RSAFormatter = new RSAPKCS1SignatureFormatter(rsa);

                    //Set the hash algorithm to SHA256.
                    RSAFormatter.SetHashAlgorithm("SHA256");

                    //Create a signature for HashValue and return it.
                    byte[] signedHash = RSAFormatter.CreateSignature(hash);
                    //Create an RSAPKCS1SignatureDeformatter object and pass it the  
                    //RSA instance to transfer the key information.
                    RSAPKCS1SignatureDeformatter RSADeformatter = new RSAPKCS1SignatureDeformatter(rsa);
                    RSADeformatter.SetHashAlgorithm("SHA256");
                    //Verify the hash and display the results to the console. 
                    return RSADeformatter.VerifySignature(hash, signedHash);
                }
            }
            catch (CryptographicException e)
            {
                return false;
            }
        }

        public static byte[] Format(byte[] data)
        {
            byte[] SignedHash = null;
            try
            {
                //Create a new instance of RSA.
                using (RSA rsa = RSA.Create())
                {
                    byte[] hash;
                    using (SHA256 sha256 = SHA256.Create())
                    {
                        hash = sha256.ComputeHash(data);
                    }
                    //Create an RSASignatureFormatter object and pass it the 
                    //RSA instance to transfer the key information.
                    RSAPKCS1SignatureFormatter RSAFormatter = new RSAPKCS1SignatureFormatter(rsa);

                    //Set the hash algorithm to SHA256.
                    RSAFormatter.SetHashAlgorithm("SHA256");

                    //Create a signature for HashValue and return it.
                    SignedHash = RSAFormatter.CreateSignature(hash);
                }
            }
            catch (CryptographicException e)
            {
            }
            return SignedHash;
        }
    }
}
