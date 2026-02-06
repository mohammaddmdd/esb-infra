using System;
using System.Security.Cryptography;
using System.Text;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class SignatureUtil : ISignatureUtil
    {
        public byte[] SignData(string dataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignData(dataToSign, rsaProvider, HashAlgorithmName.SHA1, Encoding.UTF8);
        }

        public byte[] SignData(string dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding)
        {
            return SignData(encoding.GetBytes(dataToSign), rsaProvider, hashAlgorithmName);
        }

        public byte[] SignData(byte[] dataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignData(dataToSign, rsaProvider, HashAlgorithmName.SHA1);
        }

        public byte[] SignData(byte[] dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
        {
            return rsaProvider.SignData(dataToSign, hashAlgorithmName.Name);
        }

        public string SignDataBase64(string dataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignDataBase64(dataToSign, rsaProvider, HashAlgorithmName.SHA1, Encoding.UTF8);
        }

        public string SignDataBase64(string dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding)
        {
            return SignDataBase64(encoding.GetBytes(dataToSign), rsaProvider, hashAlgorithmName);
        }

        public string SignDataBase64(byte[] dataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignDataBase64(dataToSign, rsaProvider, HashAlgorithmName.SHA1);
        }

        public string SignDataBase64(byte[] dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
        {
            return Convert.ToBase64String(SignData(dataToSign, rsaProvider, hashAlgorithmName));
        }

        public byte[] SignHash(string hashedDataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignHash(hashedDataToSign, rsaProvider, HashAlgorithmName.SHA1, Encoding.UTF8);
        }

        public byte[] SignHash(string hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding)
        {
            return SignHash(encoding.GetBytes(hashedDataToSign), rsaProvider, hashAlgorithmName);
        }

        public byte[] SignHash(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignHash(hashedDataToSign, rsaProvider, HashAlgorithmName.SHA1);
        }

        public byte[] SignHash(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
        {
            return rsaProvider.SignHash(hashedDataToSign, hashAlgorithmName.Name);
        }

        public string SignHashBase64(string hashedDataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignHashBase64(hashedDataToSign, rsaProvider, HashAlgorithmName.SHA1, Encoding.UTF8);
        }

        public string SignHashBase64(string hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding)
        {
            return SignHashBase64(encoding.GetBytes(hashedDataToSign), rsaProvider, hashAlgorithmName);
        }

        public string SignHashBase64(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider)
        {
            return SignHashBase64(hashedDataToSign, rsaProvider, HashAlgorithmName.SHA1);
        }

        public string SignHashBase64(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
        {
            return Convert.ToBase64String(SignHash(hashedDataToSign, rsaProvider, hashAlgorithmName));
        }

        public bool VerifyData(string dataToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider)
        {
            return VerifyData(dataToVerify, base64SignedData, rsaProvider, HashAlgorithmName.SHA1, Encoding.UTF8);
        }

        public bool VerifyData(string dataToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding)
        {
            return VerifyData(encoding.GetBytes(dataToVerify), Convert.FromBase64String(base64SignedData), rsaProvider, hashAlgorithmName);
        }

        public bool VerifyData(byte[] dataToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider)
        {
            return VerifyData(dataToVerify, signedData, rsaProvider, HashAlgorithmName.SHA1);
        }

        public bool VerifyData(byte[] dataToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
        {
            return rsaProvider.VerifyData(dataToVerify, hashAlgorithmName.Name, signedData);
        }

        public bool VerifyHash(string hashToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider)
        {
            return VerifyHash(hashToVerify, base64SignedData, rsaProvider, HashAlgorithmName.SHA1, Encoding.UTF8);
        }

        public bool VerifyHash(string hashToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding)
        {
            return VerifyHash(encoding.GetBytes(hashToVerify), Convert.FromBase64String(base64SignedData), rsaProvider, hashAlgorithmName);
        }

        public bool VerifyHash(byte[] hashToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider)
        {
            return VerifyHash(hashToVerify, signedData, rsaProvider, HashAlgorithmName.SHA1);
        }

        public bool VerifyHash(byte[] hashToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName)
        {
            return rsaProvider.VerifyHash(hashToVerify, hashAlgorithmName.Name, signedData);
        }
    }
}