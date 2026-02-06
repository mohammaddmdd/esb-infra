using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using UnitTest.Infrastructure;
using Xunit;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Cms.Sahand.Idv.Models;

namespace MediatorTests.Public.Cms.Idv
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Cms.Sahand.Idv.Mediator>
    {
        public static IEnumerable<object[]> TestData;

        private static string GenerateDataModel(int trace, long tokenRequestorId, string tokenUniqueReference, string correlationId,
                                                string iranianPaymentAccountReference, long nationalCode, string mobile, string fristName,
                                                string lastName, ulong pan, int expireDate, int cvv2)
        {
            return $@"{{
                        ""trace"": {trace},
                        ""tokenRequestorId"": {tokenRequestorId},
                        ""tokenUniqueReference"": ""{tokenUniqueReference}"",
                        ""correlationId"": ""{correlationId}"",
                        ""iranianPaymentAccountReference"": ""{iranianPaymentAccountReference}"",
                        ""personInfo"": {{
                                ""nationalCode"": {nationalCode},
                                ""mobile"": ""{mobile}"",
                                ""fristName"": ""{fristName}"",
                                ""lastName"": ""{lastName}""
                                         }},
                        ""encCardInfo"": {{
                                ""pan"": {pan},
                                ""expireDate"": {expireDate},
                                ""cvv2"": {cvv2}
                                      }}
                      }}";
        }

        #region NotSendData
        [Fact]
        public async Task Mediator_NotSendTrace_ThrowStatusCode400()
        {          
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("trace");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        [Fact]
        public async Task Mediator_NotSendTokenRequestorId_ThrowStatusCode400()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("tokenRequestorId");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        [Fact]
        public async Task Mediator_NotSendTokenUniqueReference_ThrowStatusCode400()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("tokenUniqueReference");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        [Fact]
        public async Task Mediator_NotSendCorrelationId_ThrowStatusCode400()
        { 
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("correlationId");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        [Fact]
        public async Task Mediator_NotSendIranianPaymentAccountReference_ThrowStatusCode400()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("iranianPaymentAccountReference");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        [Fact]
        public async Task Mediator_NotSendNationalCode_ThrowStatusCode400()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("personInfo.nationalCode");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        [Fact]
        public async Task Mediator_NotSendPan_ThrowStatusCode400()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("encCardInfo.pan");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        [Fact]
        public async Task Mediator_NotSendExpireDate_ThrowStatusCode400()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140123, 1);

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("encCardInfo.expireDate");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:REQUIRED_FIELD", response);
        }
        #endregion

        #region InvalidData
        [Fact]
        public async Task Mediator_SendDataWithMoreLength_ThrowStatusCode400WithINVALIDLENGTHMessage()
        {
            //var testData = GenerateDataModel(int trace, long tokenRequestorId, string tokenUniqueReference, string correlationId,
            //                                    string iranianPaymentAccountReference, long nationalCode, string mobile, string fristName,
            //                                    string lastName, ulong pan, int expireDate, int cvv2);
            var testData = GenerateDataModel(123456789, 123456789012
                , "123456789abcdefghijklmnopqrstuvwxyz 123456789abcdefghijklmnopqrstuvwxyz"
                , "123456789abcdefghijklmnopqrstuvwxyz 123456789abcdefghijklmnopqrstuvwxyz"
                , "123456789abcdefghijklmnopqrstuvwxyz 123456789abcdefghijklmnopqrstuvwxyz"
                , 12345678901234
                , "123456789abcdefgh"
                , "123456789abcdefghijklmnopqrstuvwxyz 123456789abcdefghijklmnopqrstuvwxyz"
                , "123456789abcdefghijklmnopqrstuvwxyz 123456789abcdefghijklmnopqrstuvwxyz"
                , 12345678901234567890, 1234567, 1);
            DispatcherMessage.SetExtraValue("DecryptedRequest", testData);

            var jObject = JObject.Parse(testData);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:INVALID_LENGTH", response);
        }
        [Fact]
        public async Task Mediator_SendTokenRequestorIdWithLessLength_ThrowStatusCode400WithINVALIDLENGTHMessage()
        {
            var testData = GenerateDataModel(8, 1234567890, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140310, 1);

            DispatcherMessage.SetExtraValue("DecryptedRequest", testData);

            var jObject = JObject.Parse(testData);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:INVALID_LENGTH", response);
        }
        [Fact]
        public async Task Mediator_SendPanWithLessLength_ThrowStatusCode400WithINVALIDLENGTHMessage()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 123456789012345, 140310, 1);
            DispatcherMessage.SetExtraValue("DecryptedRequest", testData);

            var jObject = JObject.Parse(testData);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:INVALID_LENGTH", response);
        }
        [Fact]
        public async Task Mediator_SendExpireDateWithLessLength_ThrowStatusCode400WithINVALIDLENGTHMessage()
        {
            var testData = GenerateDataModel(8,12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 12345, 1);
            DispatcherMessage.SetExtraValue("DecryptedRequest", testData);

            var jObject = JObject.Parse(testData);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:INVALID_LENGTH", response);
        }
        [Fact]
        public async Task Mediator_SendExpireDateWithInvalidFormat_ThrowStatusCode400WithINVALIDFORMATMessage()
        {
            var testData = GenerateDataModel(8, 12345678901, "Test50", "Test36", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140020, 1);
            DispatcherMessage.SetExtraValue("DecryptedRequest", testData);

            var jObject = JObject.Parse(testData);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:400", response);
            Assert.Contains(@"code:INVALID_FORMAT", response);
        }
        #endregion

        [Fact]
        public async Task Mediator_ValidData_CMSSuccessResponse()
        {
            var testData = GenerateDataModel(46545, 12345678911, "1000088", "200000088", "Test29", 13, "Test13", "Name50", "Family50", 1234567890123456789, 140310, 1);
            DispatcherMessage.SetExtraValue("DecryptedRequest", testData);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"<com.fanap.cms.service.valueobjects.EMVIdentificationAndVerificationTokenResponseVO>
                                                     <rsCode>Success</rsCode>
                                                     <inputData>General</inputData>
                                                     <message>عمليات با موفقيت انجام شد</message>
                                                     <coreRSCode></coreRSCode>
                                                     <trace>46545</trace>
                                                     <identifier>02896300088</identifier>
                                                     <uniqueReference>1000088</uniqueReference>
                                                     <correlation>200000088</correlation>
                                                     <activationMethods>
                                                     <type>TEXT_TO_CARDHOLDER</type>
                                                     <value>09127280369</value>
                                                     </activationMethods>
                                                     <expireDate>140310</expireDate>
                                                    </com.fanap.cms.service.valueobjects.EMVIdentificationAndVerificationTokenResponseVO>";


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"status:0", response);
        }
    }
}
