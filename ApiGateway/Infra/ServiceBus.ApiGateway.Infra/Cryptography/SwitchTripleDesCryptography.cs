using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Infra.Cryptography
{
    public class SwitchTripleDesCryptography : ISwitchTripleDesCryptography
    {
        private const int _msgSizeLength = 2;
        private static readonly TripleDESCryptoServiceProvider _coder = new TripleDESCryptoServiceProvider();
        private static bool isInitialize = false;
        private static TripleDESCryptoServiceProvider Coder
        {
            get
            {
                if (!isInitialize)
                {
                    _coder.Key = Core.Business.Cryptography.HexStringToByteArray(SystemSettings.RequestManagerOptions.SwitchSymmetricKey);
                    _coder.Mode = CipherMode.ECB;
                    _coder.Padding = PaddingMode.None;
                    isInitialize = true;
                }
                return _coder;
            }
        }

        public byte[] Encrypt(byte[] dataToEncrypt)
        {
            byte[] msgLength = new byte[_msgSizeLength];
            MemoryStream dest = new MemoryStream();
            int resultLength = (int)(Math.Ceiling((double)(dataToEncrypt.Length) / (Coder.BlockSize / 8)) * Coder.BlockSize / 8);
            byte[] newSrc = new byte[resultLength];
            for (int i = _msgSizeLength - 1; i >= 0; i--)
            {
                msgLength[i] = (byte)(resultLength % 0x100);
                resultLength >>= 8;
            }
            for (int i = 0; i < dataToEncrypt.Length; i++)
            {
                newSrc[i] = dataToEncrypt[i];
            }
            dest.Write(msgLength, 0, _msgSizeLength);
            CryptoStream cStream = new CryptoStream(dest, Coder.CreateEncryptor(Coder.Key, Coder.IV), CryptoStreamMode.Write);
            cStream.Write(newSrc, 0, newSrc.Length);
            return dest.ToArray();
        }

        public string Decrypt(byte[] dataToDecrypt)
        {
            byte[] newArr = new byte[dataToDecrypt.Length - 2];
            Array.Copy(dataToDecrypt, 2, newArr, 0, newArr.Length);
            var src = new MemoryStream(newArr);
            var cStream = new CryptoStream(src, Coder.CreateDecryptor(), CryptoStreamMode.Read);
            var dest = new byte[dataToDecrypt.Length];
            cStream.Read(dest, 0, dataToDecrypt.Length);
            return new UTF8Encoding().GetString(dest).Replace("\0", "");
        }
    }
}
