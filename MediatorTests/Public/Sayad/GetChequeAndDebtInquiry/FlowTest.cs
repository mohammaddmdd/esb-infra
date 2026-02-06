using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayad.GetChequeAndDebtInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.Sayad.GetChequeAndDebtInquiry.Mediator>
    {
        [Fact]
        public async Task Mediator_Successful()
        {
            //DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
            //                                ""ChequeSerial"":""12345678912345678""
            //                           ");
            //await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
   <soap:Header> 
       <SOAP-SEC:Signature MustUnderstand = ""1"" xmlns:SOAP-SEC=""http://schemas.xmlsoap.org/soap/security/2000-12"">       
                <Signature xmlns=""http://www.w3.org/2000/09/xmldsig#"">        
                    <SignedInfo>        
                       <CanonicalizationMethod Algorithm=""http://www.w3.org/2001/10/xml-exc-c14n#""/>         
                        <SignatureMethod Algorithm=""http://www.w3.org/2001/04/xmldsig-more#rsa-sha256""/>          
                         <Reference URI=""#Body"">           
                             <Transforms>           
                               <Transform Algorithm=""http://www.w3.org/2001/10/xml-exc-c14n#""/>            
                             </Transforms>            
                             <DigestMethod Algorithm=""http://www.w3.org/2001/04/xmlenc#sha256""/>             
                             <DigestValue>lr5to49hyUYRm4DMLjovpw6QH9+RpkRxO24b1eV/pN4=</DigestValue>             
                         </Reference>             
                         </SignedInfo>             
                         <SignatureValue>E3YN3N+HulDAqxlGUXgyIqQLQkSQ/n96hMObSK1YNwf3X7xEKsmz+HLnHxP/S3iCEnwFpHt9NX/czRjH9Z7C/G0a0ooQgOf/ZXuuxA94g6orZZ1/ugmE1BeQcg4UQPNxh68jeB5khvg91NDUvRhmhFzDNNmwMIHu8URJurMzO/nAq/ixh/gElNR0MluYEorQScRVFk3kzzDeYNalr/yZOekvmu5j6fLKcj8SnZbuoTkkRk5xxOVCX8FA7jxReO6ss1sgr3DPF2ZT/19x4kWfK6oBwUXEaec0klQAKHyrTLUjGGVDFmiM+hsBWUM+Xb3X/37kp6Bh8ecTc2/KQAdhag==</SignatureValue>                                                
                         <KeyInfo>                                                
                            <X509Data>                                                
                                <X509Certificate>MIIFEjCCA/qgAwIBAgISAM6JIZI/gumUiFyL7MSeJDqMMA0GCSqGSIb3DQEBCwUAMEExEzARBgNVBAMMCkJhbmtlcnMgQ0ExHTAbBgNVBAoMFENlbnRyYWwgQmFuayBvZiBJcmFuMQswCQYDVQQGEwJJUjAeFw0yMDA2MDYwNjExMjFaFw0yMjA2MDYwNjExMjFaMIHUMQswCQYDVQQGEwJJUjExMC8GA1UECgwo2KjYp9mG2qkg2YXYsdqp2LLbjCDYrCDYpyDYpy1CTUpJSVJUSFhYWDEYMBYGA1UEAxMPYmFua1NpZ25FbmNyeXB0MRYwFAYDVQQqDA3Zvtix24wg2YbYp9iyMRkwFwYDVQQEDBDYs9iq2KfYsdiy2KfYr9mHMRkwFwYDVQQFExAxMDAwMDAyMTMwMTgwNTAzMSowKAYJKoZIhvcNAQkBFhtwX3NhdHRhcnphZGVoQG1vZGVybmlzYy5jb20wggEiMA0GCSqGSIb3DQEBAQUAA4IBDwAwggEKAoIBAQC1WvtRMJGTlR3J0Wadc6vAZZIQ4NLxB4nxzD/q/gzVKRHXV/RKlD6WilLazqCliug7xxPUH26qt3kDMBVvHtXDhYmEyvpfMVOpDd0VMJbFMLRIM4DQkYrFuXYgRYLVIuYhA0gtQq7t6hpcfx7gGdpLgeXuXneGUZiS5uV7Oc1eDgkBeXi3GAnIX4JfyE7/CAvN7E2aKm1DcNrbggLSLloD/Yp9zTuuXxuvmDpZBANGRbCFOTu2OuZ+2V0+kDch/cjpGitN5mEUVXdLh4nvnIbIaSvddfsLo5ESYXgytzG+Nx844kk9RqtHLVbFimh/ss78ZE0q4gwdEIU1gjJE1Xy1AgMBAAGjggFuMIIBajAZBgNVHSAEEjAQMA4GDGCCbGW0lOL5cQEBAzB7BgNVHR8EdDByMHCgbqBshmpsZGFwOi8vbGRhcC5uYW1hZC50c3QuZGM6Mzg5L2NuPUJhbmtlcnMgQ0EsIG89Q2VudHJhbCBCYW5rIG9mIElyYW4sIGM9aXIgP2NlcnRpZmljYXRlUmV2b2NhdGlvbkxpc3Q7YmluYXJ5MA4GA1UdDwEB/wQEAwIF4DAJBgNVHRMEAjAAMCAGA1UdJQEB/wQWMBQGCCsGAQUFBwMCBggrBgEFBQcDATAdBgNVHQ4EFgQUQKJQda4mozYCijtJ8cUDEgDnW5AwUwYIKwYBBQUHAQEERzBFMEMGCCsGAQUFBzABhjdodHRwOi8vb2NzcC5uYW1hZC50c3QuZGM6ODA4MC9vY3NwLWludGVyZmFjZS9yZXNwb25kZXIvMB8GA1UdIwQYMBaAFFQTtYp7uNOq2gbn5C4M7ipYlixvMA0GCSqGSIb3DQEBCwUAA4IBAQA7xlUf/KcOoseN5xXfHy8bq9p1terqw/wkOn1IXS0UlL+Lk/Ngu19rSAESqs0rWuEzuX6Xkt//AQD830tbTdXrC7fv23jCVOjFBRRBp1H816synivq8tUMa2dcjdjjICe9iyf8jiAmqpdOt8hhSBwj3Q0FYSYH1mFq0Gey8dQah9EPInueDlkIJJwGUH7WUHErhJwfo0SGi3sKyNY6pJ/4mwdrmrsSFOSyyQxGbJe9wgXj+Siuhywx3n/lwlF8KvCRlpqDTKPUCE6OCY9kDPotgUKGhoppcJ/OrR+Cg2tCxxAbltoJ4RhrZezCwpJCewrld/5BKe7o4OIp/MW/QCwA</X509Certificate>
                            </X509Data>                                                                   
                         </KeyInfo>                                                                   
                </Signature>                                                                   
       </SOAP-SEC:Signature>                                                                      
   </soap:Header>                                                                       
   <soap:Body id=""Body"">   
       <GetChequeAndDebtInquiryResponse xmlns=""http://tempuri.org/"">   
           <GetChequeAndDebtInquiryResult>   
              <IBAN>IR920160000000000717891492</IBAN>   
              <AccountOwnerInquiryStatus>   
                 <PersonInquiryStatus>   
                    <Name>علی داودآبادی</Name>     
                    <Identifier>0534352212</Identifier>     
                    <Reserve1> 0 </Reserve1>     
                 </PersonInquiryStatus>
                 <PersonInquiryStatus>   
                    <Name>علی داودآبادی</Name>     
                    <Identifier>0534352212</Identifier>     
                    <Reserve1> 0 </Reserve1>     
                 </PersonInquiryStatus>  
              </AccountOwnerInquiryStatus>     
              <ErrorCode>400</ErrorCode>     
              <ErrorDescription>OK</ErrorDescription>     
              <IssuanceDate/>     
              <ExpireDate/>     
              <Reserve1>0</Reserve1>     
              <ChequeDetailStatusTypeCode>2</ChequeDetailStatusTypeCode>     
              <ChequeDetailStatusTypeName>وصول</ChequeDetailStatusTypeName>     
              <ChequeDetailStatusDescription/>     
              <MediaType>BANS</MediaType>     
              <BranchRequestCode>1600160</BranchRequestCode >     
              <BranchRequestName>شعبه مرکزی</BranchRequestName>        
           </GetChequeAndDebtInquiryResult>        
       </GetChequeAndDebtInquiryResponse>        
   </soap:Body >
</soap:Envelope > ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidChequeSerial_ThrowException_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                            ""ChequeSerial"":""12345678912345678""
                                       ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
               {
                   await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
               });

        }

        [Fact]
        public async Task Mediator_EmptyChequeSerial_ThrowException_1114()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                            ""ChequeSerial"":""
                                       ");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
    }
}
