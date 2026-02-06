using System;
using Fanap.IPG.Common.IPGApplication;
using System.Security.Cryptography;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.IO;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Fanap.IPG.Common
{
    public static class Cryptography
    {
        private const int _msgSizeLength = 2;
        private static bool isInitialize = false;
        private const string _passwordChars = "0123456789acbdefghijklmnopqrstuvwxyzACBDEFGHIJKLMNOPQRSTUVWXYZ";
          
        #region RSA Methods
        /// <summary>
        /// generate key and returns public key and load private key on containerName
        /// </summary>
        /// <param name="keyLength">length of the key</param>
        /// <param name="containerName">the containerName thar privateKey load on it</param>
        /// <returns>public key</returns>
        public static string GenerateKey(int keyLength, string containerName)
        {
            string publicKey = "";
            try
            {
                RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(keyLength);
                publicKey = rsa.ToXmlString(false);//return publicKey
                rsa.ToXmlString(true);//return privateKey
            }
            catch (Exception )
            {

            }
            return publicKey;
        }
        public static void LoadPrivateKey(string containerName, string privateKey)
        {
            CspParameters cs = new CspParameters();
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(cs);
            cs = new CspParameters();
            cs.KeyContainerName = containerName;
            rsa = new RSACryptoServiceProvider(cs);
            rsa.FromXmlString(privateKey);
        }

        public static string RSAEncryptData(string input, string publickey,string exponent)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            string xmlKey = "<RSAKeyValue><Modulus>" + publickey + "</Modulus><Exponent>" + exponent + "</Exponent></RSAKeyValue>";
            rsa.FromXmlString(xmlKey);
            byte[] baPlainbytes = Encoding.UTF8.GetBytes(input);
            byte[] baCipherbytes = rsa.Encrypt(baPlainbytes, false);
            return Convert.ToBase64String(baCipherbytes);
        }

        public static string RSADecryptData(string input, string privatekey)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(privatekey);
            byte[] baCypherBytes = Convert.FromBase64String(input);
            byte[] baPlainBytes = rsa.Decrypt(baCypherBytes, false);
            return Encoding.UTF8.GetString(baPlainBytes);
        }
        
        public static string SignData(string data, string keyContainerName)
        {
            CspParameters cs = new CspParameters();
            cs.KeyContainerName = keyContainerName;
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(cs);
            byte[] signMain = rsa.SignData(Encoding.UTF8.GetBytes(data), new SHA1CryptoServiceProvider());
            string sign = Convert.ToBase64String(signMain);
            return sign;
        }
     
        #endregion

        #region SHA Methods
        public static string ToSHA512(string src)
        {
            byte[] pass = Encoding.UTF8.GetBytes(src);
            var encoder = new SHA512CryptoServiceProvider();
            byte[] result = encoder.ComputeHash(pass);
            //string dest = ByteArrayToHexString(result);
            string dest =System.Text.Encoding.Default.GetString(result);
            encoder.Clear();
            return dest;
        }
        public static string ToSHA1(string src)
        {
            string dest = ByteArrayToHexString(ToSHA1Main(src));
            return dest;
        }
        public static byte[] ToSHA1Main(string src)
        {
            byte[] data = Encoding.UTF8.GetBytes(src);
            var encoder = new SHA1CryptoServiceProvider();
            byte[] result = encoder.ComputeHash(data);
            return result;
        }

        public static string ByteArrayToHexString(byte[] hashArray)
        {
            string hash = "";
            char t;
            int major, minor;
            for (int i = 0; i < hashArray.Length; i++)
            {
                major = hashArray[i] / 16;
                minor = hashArray[i] % 16;
                if (major >= 10) { t = (char)('A' + (major - 10)); }
                else { t = (char)('0' + (major)); }
                hash += t;
                if (minor >= 10) { t = (char)('A' + (minor - 10)); }
                else { t = (char)('0' + (minor)); }
                hash += t;
            }
            return hash;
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
      
        #endregion

        #region AES Methods
        public static string AesEncrypt(string data, string key)
        {
            byte[] toEncryptArry = Encoding.UTF8.GetBytes(data);
            byte[] keyArry = Convert.FromBase64String(key);
            AesCryptoServiceProvider aes = new AesCryptoServiceProvider
            {
                Key = keyArry,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.ISO10126
            };
            ICryptoTransform cTransform = aes.CreateEncryptor();
            byte[] encrypted = cTransform.TransformFinalBlock(toEncryptArry, 0, toEncryptArry.Length);
            return Convert.ToBase64String(encrypted);
        }
        public static string AesDecrypt(string data, string key)
        {
            byte[] toDecryptArry = Convert.FromBase64String(data);
            byte[] keyArry = Convert.FromBase64String(key);
            AesCryptoServiceProvider aes = new AesCryptoServiceProvider
            {
                Key = keyArry,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.ISO10126
            };
            ICryptoTransform cTransform = aes.CreateDecryptor();
            byte[] decrypted = cTransform.TransformFinalBlock(toDecryptArry, 0, toDecryptArry.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
        #endregion

        #region AES128+CBC Methods
        public static string AesEncryptCBC(string data, string key, string iv)
        {
            byte[] toEncryptArry = Encoding.UTF8.GetBytes(data);
            byte[] keyArry = Encoding.UTF8.GetBytes(key);
            byte[] ivByte = Encoding.UTF8.GetBytes(iv);
            RijndaelManaged rm = new RijndaelManaged();
            AesCryptoServiceProvider aes = new AesCryptoServiceProvider
            {
                Key = keyArry,
                Mode = CipherMode.CBC,
                Padding = PaddingMode.ISO10126,
                KeySize = 128
            };
            ICryptoTransform cTransform = rm.CreateEncryptor(keyArry, ivByte);
            //ICryptoTransform cTransform = aes.CreateEncryptor();
            byte[] encrypted = cTransform.TransformFinalBlock(toEncryptArry, 0, toEncryptArry.Length);
            return Convert.ToBase64String(encrypted);
        }

        public static string AesEncryptCBCWithPKCPadding(string data, string key, string iv)
        {
            byte[] toEncryptArry = Encoding.UTF8.GetBytes(data);
            byte[] keyArry = Encoding.UTF8.GetBytes(key);
            byte[] ivByte = Encoding.UTF8.GetBytes(iv);
            RijndaelManaged rm = new RijndaelManaged();
            AesCryptoServiceProvider aes = new AesCryptoServiceProvider
            {
                
                Key = keyArry,
                Mode = CipherMode.CBC,
                Padding = PaddingMode.ISO10126,
                KeySize = 128
            };
            //ICryptoTransform cTransform = rm.CreateEncryptor(keyArry, ivByte);
            ICryptoTransform cTransform = aes.CreateEncryptor(keyArry, ivByte);
            byte[] encrypted = cTransform.TransformFinalBlock(toEncryptArry, 0, toEncryptArry.Length);
            return Convert.ToBase64String(encrypted);
        }

        public static string AesDecryptCBC(string data, string key, string iv)
        {
            byte[] toDecryptArry = Convert.FromBase64String(data);
            byte[] keyArry = Encoding.UTF8.GetBytes(key);
            byte[] ivByte = Encoding.UTF8.GetBytes(iv);
            RijndaelManaged rm = new RijndaelManaged();
            AesCryptoServiceProvider aes = new AesCryptoServiceProvider
            {
                Key = keyArry,
                Mode = CipherMode.CBC,
                Padding = PaddingMode.ISO10126,
                KeySize = 128
            };
            ICryptoTransform cTransform = rm.CreateDecryptor(keyArry, ivByte);
            //ICryptoTransform cTransform = aes.CreateDecryptor();
            byte[] decrypted = cTransform.TransformFinalBlock(toDecryptArry, 0, toDecryptArry.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
        #endregion

        #region TripleDES
        
        public static string EncryptTDES(string input, string TDESKey)
        {
            return EncryptTDESStr(input,TDESKey);
        }

        public static string Encrypt3DES(this string input ,string TDESKey)
        {
            return EncryptTDESStr(input,TDESKey);
        }

        public static string EncryptTDESStr(string input, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            byte[] toEncryptArray = Encoding.UTF8.GetBytes(input);
            var keyArray = Encoding.UTF8.GetBytes(key);

            var tdes = new TripleDESCryptoServiceProvider
            {
                Key = keyArray,
                Mode = CipherMode.ECB,
                Padding = paddingMode
            };

            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();

            return ByteArrayToHexString(resultArray);
        }

        public static string DecryptTDES(string cipherString, string TDESKey)
        {
            return DecryptTDESStr(cipherString,TDESKey);
        }
     
        public static string Decrypt3DES(this string cipherString,string TDESKey)
        {
            return DecryptTDESStr(cipherString,TDESKey);
        }

        public static string DecryptTDESStr(string cipherString, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            byte[] toEncryptArray = HexStringToByteArray(cipherString);
            var keyArray = Encoding.UTF8.GetBytes(key);

            var tdes = new TripleDESCryptoServiceProvider
            {
                Key = keyArray,
                Mode = CipherMode.ECB,
                Padding = paddingMode
            };

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();

            return Encoding.UTF8.GetString(resultArray);
        }       

        public static bool TryDecryptTDES(string cipherString, string master3Deskey,out string decryptedValue,out string errorMessage)
        {
            errorMessage = null;
            bool isDecrypted = false;
            decryptedValue = null;
            try
            {
                decryptedValue = DecryptTDESStr(cipherString, master3Deskey, PaddingMode.PKCS7);
                if (!string.IsNullOrEmpty(decryptedValue))
                    isDecrypted = true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                StaticLogger.Logger.Warning($"--error in TryDecryptTDES -- for master3DeSkey: {master3Deskey.ToHash256()} . its value length :{cipherString.Length} and error message: {errorMessage}");
            }
            return isDecrypted;
        }

        /// <summary>
        /// used mainly for Control Panel In UtilityProject
        /// </summary>
        /// <param name="cipherString"></param>
        /// <param name="master3Deskey"></param>
        /// <param name="encryptedValue"></param>
        /// <param name="errorMessage"></param>
        /// <returns></returns>
        public static bool TryEncryptTDES(string cipherString, string master3Deskey,out string encryptedValue,out string errorMessage)
        {
            errorMessage = null;
            bool isEncrypted = false;
            encryptedValue = null;
            try
            {
                encryptedValue = EncryptTDESStr(cipherString, master3Deskey, PaddingMode.PKCS7);
                if (!string.IsNullOrEmpty(encryptedValue))
                    isEncrypted = true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                StaticLogger.Logger.Warning($"--error in TryEncryptTDES -- for master3Deskey: {master3Deskey.ToHash256()} . its value length :{cipherString.Length} and error message: {errorMessage}");
            }
            return isEncrypted;
        }

        #endregion

        public static bool ValidateSignature(string base64PublicKey, string base64Exponent, byte[] hash, string base64Signature)
        {
            //StaticLogger.Logger.Information(string.Format("#base64PublicKey {0}", base64PublicKey));
            string xmlKey = "<RSAKeyValue><Modulus>" + base64PublicKey + "</Modulus><Exponent>" + base64Exponent + "</Exponent></RSAKeyValue>";
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(xmlKey);
            return rsa.VerifyHash(hash, "SHA1", Convert.FromBase64String(base64Signature));
        }

        public static byte[] EncodeMessage(string msg)
        {
            return new byte[0];
        }

        public static string DecodeMessage(byte[] msg)
        {
            return "";
        }

        public static int GetMessageLength(byte[] msg, ref int offset)
        {
            int result = 0;
            for (int i = 0; i < _msgSizeLength; i++)
            {
                result <<= 8;
                result += msg[offset++];
            }
            return result;
        }
    }
}
