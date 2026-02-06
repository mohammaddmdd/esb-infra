using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Models;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.RequestModelBuilder
{
    public class CertificateModelBuilder
    {
        public static X509Certificate2 Create()
        {
            try
            {
                //var strCert = File.ReadAllText(@"C:\Users\h.farahdel\Desktop\Certificate.pfx");
                //var certByte = Encoding.UTF8.GetBytes(strCert);
                //X509Certificate2 certificate = new X509Certificate2(certByte, "123");
                //var desr = strCert.JsonDeserialize<X509Certificate2>();
                //return desr;
                return new X509Certificate2();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
