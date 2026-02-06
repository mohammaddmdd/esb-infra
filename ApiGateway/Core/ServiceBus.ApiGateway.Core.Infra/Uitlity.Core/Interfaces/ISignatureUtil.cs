using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface ISignatureUtil
    {
        byte[] SignData(string dataToSign, RSACryptoServiceProvider rsaProvider);
        byte[] SignData(byte[] dataToSign, RSACryptoServiceProvider rsaProvider);
        byte[] SignData(byte[] dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName);
        byte[] SignData(string dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding);
        string SignDataBase64(string dataToSign, RSACryptoServiceProvider rsaProvider);
        string SignDataBase64(byte[] dataToSign, RSACryptoServiceProvider rsaProvider);
        string SignDataBase64(byte[] dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName);
        string SignDataBase64(string dataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding);
        byte[] SignHash(string hashedDataToSign, RSACryptoServiceProvider rsaProvider);
        byte[] SignHash(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider);
        byte[] SignHash(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName);
        byte[] SignHash(string hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding);
        string SignHashBase64(string hashedDataToSign, RSACryptoServiceProvider rsaProvider);
        string SignHashBase64(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider);
        string SignHashBase64(byte[] hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName);
        string SignHashBase64(string hashedDataToSign, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding);
        bool VerifyData(string dataToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider);
        bool VerifyData(byte[] dataToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider);
        bool VerifyData(byte[] dataToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName);
        bool VerifyData(string dataToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding);
        bool VerifyHash(string hashToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider);
        bool VerifyHash(byte[] hashToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider);
        bool VerifyHash(byte[] hashToVerify, byte[] signedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName);
        bool VerifyHash(string hashToVerify, string base64SignedData, RSACryptoServiceProvider rsaProvider, HashAlgorithmName hashAlgorithmName, Encoding encoding);
    }
}