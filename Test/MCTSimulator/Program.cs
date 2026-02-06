using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MCTSimulator
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string inputFile = args[0];//"D:\\Test\\1.txt.GZ.SIG.ENC";  
            string outputPath = args[1]; //"D:\\Test\\Out\\"; 

            string commandType = args[2];  //
            string fileName = inputFile.Split("\\").LastOrDefault();
            //string certs = args[3];
            Console.WriteLine($"InputFileSelected: {inputFile}");
            Console.WriteLine($"OutputPathSelected: {outputPath}");
            //Console.WriteLine($"Certificate: {certs}");


            switch (commandType)
            {
                case "0":
                    {
                        Console.WriteLine("DecryptCommandSelected!");
                        var file = File.ReadAllText(inputFile);

                        if (!Path.Exists(outputPath))
                            Directory.CreateDirectory(outputPath);

                        File.WriteAllText(outputPath + fileName.Replace(".GZ.SIG.ENC", ""), file);
                        File.Delete(inputFile);
                        Console.WriteLine("Created!");
                        break;
                    }
                case "1":
                    {
                        Console.WriteLine("EncryptCommandSelected!");
                        var file = File.ReadAllText(inputFile);


                        if (!Path.Exists(outputPath))
                            Directory.CreateDirectory(outputPath);
                        File.WriteAllText(outputPath + fileName + ".GZ.SIG.ENC", file);
                        File.Delete(inputFile);
                        Console.WriteLine("Created!");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("InvalidCommandSelected!!!!");
                        break;
                    }

            }


        }


        public static byte[] Encrypt(byte[] dataToEncrypt, byte[] key = null, CipherMode cipherMode = CipherMode.ECB, PaddingMode paddingMode = PaddingMode.None)
        {
            var Coder = new TripleDESCryptoServiceProvider();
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

        public static byte[] Decrypt(byte[] dataToDecrypt, byte[] key = null, CipherMode cipherMode = CipherMode.ECB, PaddingMode paddingMode = PaddingMode.None)
        {
            var Coder = new TripleDESCryptoServiceProvider();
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
            return fromEncrypt;
        }



    }
}