using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Infra.Cryptography
{
    public class TripleDesCryptography : ITripleDesCryptography
    {
        private TripleDESCryptoServiceProvider Coder;
        public TripleDesCryptography()
        {
            Coder = new TripleDESCryptoServiceProvider();
        }

        public byte[] Encrypt(byte[] dataToEncrypt, byte[] key = null, CipherMode cipherMode = CipherMode.ECB, PaddingMode paddingMode = PaddingMode.None)
        {
            Coder.Mode = cipherMode;
            Coder.Padding = paddingMode;

            MemoryStream mStream = new MemoryStream();
            CryptoStream cStream = new CryptoStream(mStream,
                new TripleDESCryptoServiceProvider().CreateEncryptor(key, Coder.IV),
                CryptoStreamMode.Write);
            cStream.Write(dataToEncrypt, 0, dataToEncrypt.Length);
            cStream.FlushFinalBlock();
            byte[] ret = mStream.ToArray();
            cStream.Close();
            mStream.Close();
            return ret;
        }

        public string Decrypt(byte[] dataToDecrypt, byte[] key = null, CipherMode cipherMode = CipherMode.ECB, PaddingMode paddingMode = PaddingMode.None)
        {
            Coder.Mode = cipherMode;
            Coder.Padding = paddingMode;
            MemoryStream msDecrypt = new MemoryStream(dataToDecrypt);
            CryptoStream csDecrypt = new CryptoStream(msDecrypt,
                new TripleDESCryptoServiceProvider().CreateDecryptor(key, Coder.IV),
                CryptoStreamMode.Read);
            byte[] fromEncrypt = new byte[dataToDecrypt.Length];
            csDecrypt.Read(fromEncrypt, 0, fromEncrypt.Length);
            msDecrypt.Close();
            csDecrypt.Close();
            return new UTF8Encoding().GetString(fromEncrypt);
        }
    }
}
