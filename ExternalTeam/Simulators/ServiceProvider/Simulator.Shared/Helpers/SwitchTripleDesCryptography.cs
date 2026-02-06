using Simulator.Shared.Interfaces;
using Simulator.Shared.Models.Options;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Simulator.Shared.Helpers
{
    public class SwitchTripleDesCryptography : ISwitchTripleDesCryptography
    {
        private readonly SwitchToolOptions _toolOptions;
        public SwitchTripleDesCryptography(SwitchToolOptions toolOptions)
        {
            _toolOptions = toolOptions;
        }

        private const int _msgSizeLength = 2;
        private static readonly TripleDESCryptoServiceProvider _coder = new TripleDESCryptoServiceProvider();
        private static bool isInitialize = false;
        private TripleDESCryptoServiceProvider Coder
        {
            get
            {
                if (!isInitialize)
                {
                    var test = _toolOptions.SwitchSymmetricKey;
                    _coder.Key = HexStringToByteArray(test);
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

        public static byte[] HexStringToByteArray(string hexString)
        {
            if (hexString.Length % 2 != 0)
                throw new ArgumentException("Invalid lenth of hex string");

            byte[] hash = new byte[hexString.Length / 2];
            char[] stringArray = hexString.ToUpper().ToCharArray();

            for (int i = 0; i < stringArray.Length; i += 2)
            {
                int major = stringArray[i] >= 'A' ? stringArray[i] - 'A' + 10 : stringArray[i] - '0';
                int minor = stringArray[i + 1] >= 'A' ? stringArray[i + 1] - 'A' + 10 : stringArray[i + 1] - '0';
                hash[i / 2] = (byte)(major * 16 + minor);
            }
            return hash;
        }
    }
}
