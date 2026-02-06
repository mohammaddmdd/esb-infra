using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Finx.Infra.Utility
{
    public class RSACryptoServiceProviderFactory
    {
        public static RSACryptoServiceProvider Create(string xmlKey)
        {
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(xmlKey);
            return rsa;
        }

        public static RSACryptoServiceProvider Create(X509Certificate2 cert)
        {
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(cert.PrivateKey.ToXmlString(true));
            return rsa;
        }
    }
}