using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Infra.Cryptography
{
    public interface ITripleDesCryptography
    {
        byte[] Encrypt(byte[] dataToEncrypt, byte[] key = null, CipherMode cipherMode = CipherMode.ECB, PaddingMode paddingMode = PaddingMode.None);
        string Decrypt(byte[] dataToDecrypt, byte[] key = null, CipherMode cipherMode = CipherMode.ECB, PaddingMode paddingMode = PaddingMode.None);
    }

    public interface ISwitchTripleDesCryptography
    {
        byte[] Encrypt(byte[] dataToEncrypt);
        string Decrypt(byte[] dataToDecrypt);
    }
}
