using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;

namespace SiaghSignApp.CommonHelper
{
    public static class CmsSignature
    {
        public static byte[] Encode(byte[] dataToSign, X509Certificate2 signingCert, string keyXml)
        {
            CmsSigner signer;
            ContentInfo contentInfo = new ContentInfo(dataToSign);
            SignedCms signedCms = new SignedCms(contentInfo, false);

            if (signingCert.HasPrivateKey)
            {
                signer = new CmsSigner(signingCert);
                signedCms.ComputeSignature(signer);
            }
            else
            {
                RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(keyXml);
                using X509Certificate2 certWithKey = signingCert.CopyWithPrivateKey(rsa);
                signer = new CmsSigner(certWithKey);
                signedCms.ComputeSignature(signer);
            }


            byte[] myCmsMessage = signedCms.Encode();

            // The signed CMS/PKCS #7 message is ready to send.
            // The original content is included in this byte array.

            return myCmsMessage;
        }

        public static byte[] Decode(byte[] encodedMessage)
        {
            SignedCms signedCms = new SignedCms();

            // encodedMessage is the encoded message received from the sender.
            signedCms.Decode(encodedMessage);
            var content = signedCms.ContentInfo.Content;

            // Verify the signature without validating the certificate.
            signedCms.CheckSignature(true);

            return content;
        }
    }
}
