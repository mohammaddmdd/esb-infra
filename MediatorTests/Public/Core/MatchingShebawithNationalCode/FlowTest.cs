using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.MatchingShebawithNationalCode
{
    public class Mediator : MediatorInitializer<global::Mediator.Core.MatchingShebawithNationalCode.Mediator>
    {
        [Fact]
        public async Task Mediator_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:iban=""https://ibank.bankpasargad.com"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <iban:DepositIbanInquiryReceive>
                                        <iban:message02>
                                            <iban:ApplicantBicCode>MELIIRTHXXX</iban:ApplicantBicCode>
                                            <iban:IBAN>IR290570000101000002010001</iban:IBAN>
                                            <!--Optional:-->
                                            <iban:PaymentCode>123456789101112</iban:PaymentCode>
                                            <iban:RefrenceNumber>13911112000000000001</iban:RefrenceNumber>
                                            <iban:AccountType>02</iban:AccountType>
                                            <iban:CodeType>04</iban:CodeType>
                                            <iban:InquiryList>
                                                <!--1 or more repetitions:-->
                                                <iban:InquiryCode>10103679754</iban:InquiryCode>
                                                <iban:InquiryCode>4120107809</iban:InquiryCode>
                                            </iban:InquiryList>
                                        </iban:message02>
                                    </iban:DepositIbanInquiryReceive>
                                </soapenv:Body>
                            </soapenv:Envelope>");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Iban : IR290570000101000002010001", DispatcherMessage.GetExtraValue<string>("InquiryIbanRequest").Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_EmptyApplicantBicCode()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:iban=""https://ibank.bankpasargad.com"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <iban:DepositIbanInquiryReceive>
                                        <iban:message02>
                                            <iban:ApplicantBicCode></iban:ApplicantBicCode>
                                            <iban:IBAN>IR290570000101000002010001</iban:IBAN>
                                            <!--Optional:-->
                                            <iban:PaymentCode>123456789101112</iban:PaymentCode>
                                            <iban:RefrenceNumber>13911112000000000001</iban:RefrenceNumber>
                                            <iban:AccountType>02</iban:AccountType>
                                            <iban:CodeType>04</iban:CodeType>
                                            <iban:InquiryList>
                                                <!--1 or more repetitions:-->
                                                <iban:InquiryCode>10103679754</iban:InquiryCode>
                                                <iban:InquiryCode>4120107809</iban:InquiryCode>
                                            </iban:InquiryList>
                                        </iban:message02>
                                    </iban:DepositIbanInquiryReceive>
                                </soapenv:Body>
                            </soapenv:Envelope>");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidIBAN()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:iban=""https://ibank.bankpasargad.com"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <iban:DepositIbanInquiryReceive>
                                        <iban:message02>
                                            <iban:ApplicantBicCode>MELIIRTHXXX</iban:ApplicantBicCode>
                                            <iban:IBAN>290570000101000002010001</iban:IBAN>
                                            <!--Optional:-->
                                            <iban:PaymentCode>123456789101112</iban:PaymentCode>
                                            <iban:RefrenceNumber>13911112000000000001</iban:RefrenceNumber>
                                            <iban:AccountType>02</iban:AccountType>
                                            <iban:CodeType>04</iban:CodeType>
                                            <iban:InquiryList>
                                                <!--1 or more repetitions:-->
                                                <iban:InquiryCode>10103679754</iban:InquiryCode>
                                                <iban:InquiryCode>4120107809</iban:InquiryCode>
                                            </iban:InquiryList>
                                        </iban:message02>
                                    </iban:DepositIbanInquiryReceive>
                                </soapenv:Body>
                            </soapenv:Envelope>");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_InvalidAccountTypeAndCodeType()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:iban=""https://ibank.bankpasargad.com"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <iban:DepositIbanInquiryReceive>
                                        <iban:message02>
                                            <iban:ApplicantBicCode>MELIIRTHXXX</iban:ApplicantBicCode>
                                            <iban:IBAN>IR290570000101000002010001</iban:IBAN>
                                            <!--Optional:-->
                                            <iban:PaymentCode>123456789101112</iban:PaymentCode>
                                            <iban:RefrenceNumber>13911112000000000001</iban:RefrenceNumber>
                                            <iban:AccountType>01</iban:AccountType>
                                            <iban:CodeType>04</iban:CodeType>
                                            <iban:InquiryList>
                                                <!--1 or more repetitions:-->
                                                <iban:InquiryCode>10103679754</iban:InquiryCode>
                                                <iban:InquiryCode>4120107809</iban:InquiryCode>
                                            </iban:InquiryList>
                                        </iban:message02>
                                    </iban:DepositIbanInquiryReceive>
                                </soapenv:Body>
                            </soapenv:Envelope>");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_EmptyRefrenceNumber()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:iban=""https://ibank.bankpasargad.com"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <iban:DepositIbanInquiryReceive>
                                        <iban:message02>
                                            <iban:ApplicantBicCode>MELIIRTHXXX</iban:ApplicantBicCode>
                                            <iban:IBAN>IR290570000101000002010001</iban:IBAN>
                                            <!--Optional:-->
                                            <iban:PaymentCode>123456789101112</iban:PaymentCode>
                                            <iban:RefrenceNumber></iban:RefrenceNumber>
                                            <iban:AccountType>02</iban:AccountType>
                                            <iban:CodeType>04</iban:CodeType>
                                            <iban:InquiryList>
                                                <!--1 or more repetitions:-->
                                                <iban:InquiryCode>10103679754</iban:InquiryCode>
                                                <iban:InquiryCode>4120107809</iban:InquiryCode>
                                            </iban:InquiryList>
                                        </iban:message02>
                                    </iban:DepositIbanInquiryReceive>
                                </soapenv:Body>
                            </soapenv:Envelope>");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyInquiryList()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:iban=""https://ibank.bankpasargad.com"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <iban:DepositIbanInquiryReceive>
                                        <iban:message02>
                                            <iban:ApplicantBicCode>MELIIRTHXXX</iban:ApplicantBicCode>
                                            <iban:IBAN>IR290570000101000002010001</iban:IBAN>
                                            <!--Optional:-->
                                            <iban:PaymentCode>123456789101112</iban:PaymentCode>
                                            <iban:RefrenceNumber>13911112000000000001</iban:RefrenceNumber>
                                            <iban:AccountType>02</iban:AccountType>
                                            <iban:CodeType>04</iban:CodeType>
                                            <iban:InquiryList>
                                               
                                            </iban:InquiryList>
                                        </iban:message02>
                                    </iban:DepositIbanInquiryReceive>
                                </soapenv:Body>
                            </soapenv:Envelope>");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyAccountType()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:iban=""https://ibank.bankpasargad.com"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <iban:DepositIbanInquiryReceive>
                                        <iban:message02>
                                            <iban:ApplicantBicCode>MELIIRTHXXX</iban:ApplicantBicCode>
                                            <iban:IBAN>IR290570000101000002010001</iban:IBAN>
                                            <!--Optional:-->
                                            <iban:PaymentCode></iban:PaymentCode>
                                            <iban:RefrenceNumber>13911112000000000001</iban:RefrenceNumber>
                                            <iban:AccountType></iban:AccountType>
                                            <iban:CodeType>04</iban:CodeType>
                                            <iban:InquiryList>
                                                <!--1 or more repetitions:-->
                                                <iban:InquiryCode>10103679754</iban:InquiryCode>
                                                <iban:InquiryCode>4120107809</iban:InquiryCode>
                                            </iban:InquiryList>
                                        </iban:message02>
                                    </iban:DepositIbanInquiryReceive>
                                </soapenv:Body>
                            </soapenv:Envelope>");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
