using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.MatchingShebawithNationalCodeEnd
{
    public class Mediator : MediatorInitializer<global::Mediator.Core.MatchingShebawithNationalCodeEnd.Mediator>
    {
        [Fact]
        public async Task Mediator_Successful()
        {
            var responseBody = @"{
                                    ""IsSuccess"": true,
                                    ""RsCode"": 1,
                                    ""Message"": ""عمليات با موفقيت انجام شد"",
                                    ""ResultData"": {
                                                ""DepositTitle"": ""سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي- ريالي الهام خدابنده لو"",
                                                ""PaymentCodeValid"": false,
                                                ""PaymentCode"": ""0"",
                                                ""AccountStatus"": ""03"",
                                                ""DepositNumber"": ""1.10.2010.1"",
                                                ""AccountComment"": null,
                                                ""Iban"": ""IR290570000101000002010001"",
                                                ""AccountType"": ""02"",
                                                ""CodeType"": ""04"",
                                                ""InquiryValid"": false,
                                                ""InquiryList"": [
                                                                    {
                                                                        ""FirstName"": ""بيمه"",
                                                                        ""LastName"": ""مسي مهورنششاهندس"",
                                                                        ""InquiryCode"": ""10103679754"",
                                                                        ""IsValid"": true
                                                                    },
                                                                    {
                                                                        ""FirstName"": ""4120107809"",
                                                                        ""LastName"": null,
                                                                        ""InquiryCode"": ""4120107809"",
                                                                        ""IsValid"": false
                                                                    }
                                                                ]
                                                            }
                                                    }";
            DispatcherMessage.SetExtraValue("InquiryIbanResponse", responseBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RequestedIBan>IR290570000101000002010001</RequestedIBan>", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyInquiryIbanResponse()
        {
            DispatcherMessage.SetExtraValue("InquiryIbanResponse", "");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_InvalidIBAN()
        {
            var responseBody = @"{""IsSuccess"":false,""RsCode"":0,""Message"":""سپرده ای با شبای IR290570000101000002010002 وجود ندارد.""}";
            DispatcherMessage.SetExtraValue("InquiryIbanResponse", responseBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidInquiryCode()
        {
            var responseBody = @"{
                                    ""IsSuccess"":true,
                                    ""RsCode"":1,
                                    ""Message"":""عمليات با موفقيت انجام شد"",
                                    ""ResultData"":{
                                                        ""DepositTitle"":""سپرده حقيقي سرمايه گذاري كوتاه مدت حقيقي - ريالي الهام خدابنده لو"",
                                                        ""PaymentCodeValid"":false,
                                                        ""PaymentCode"":""0"",
                                                        ""AccountStatus"":""03"",
                                                        ""DepositNumber"":""1.10.2010.1"",
                                                        ""AccountComment"":null,
                                                        ""Iban"":""IR290570000101000002010001"",
                                                        ""AccountType"":""02"",
                                                        ""CodeType"":""04"",
                                                        ""InquiryValid"":false,
                                                        ""InquiryList"":[
                                                                            {
                                                                                ""FirstName"":""101036797540"",
                                                                                ""LastName"":null,
                                                                                ""InquiryCode"":""101036797540"",
                                                                                ""IsValid"":false
                                                                            }
                                                                        ]}";
            DispatcherMessage.SetExtraValue("InquiryIbanResponse", responseBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("<RsCode>02</RsCode>", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
       
    }
}
