using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace MediatorTests.Public.SamaCheque.EditCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.EditCheque.Mediator>
    {
        private static string GenerateDataModel(long idCheque, int bankCode, string iBAN, string serial, string bouncedDate,
            List<int> bouncedReason, string branchBounced, string branchOrigin, int channelKind, string currencyCode,
            float currencyRate, string deadlineDate, string letterDate, string letterNumber,
            int clearedBankCode, string clearedBranch, string clearedDate, int clearedType, string requestInfo)
        {
            return $@"{{
                        ""EditCheque"": {{
                            ""IdCheque"": {idCheque},
                            ""BankCode"": {bankCode},
                            ""IBAN"": ""{iBAN}"",
                            ""Serial"": ""{serial}"",
                            ""BouncedDate"": ""{bouncedDate}"",
                            ""BouncedReason"": { bouncedReason.ToJson() },
                            ""BranchBounced"": ""{branchBounced}"",
                            ""BranchOrigin"": ""{branchOrigin}"",
                            ""ChannelKind"": {channelKind},
                            ""CurrencyCode"": ""{currencyCode}"",
                            ""CurrencyRate"": {currencyRate},
                            ""DeadlineDate"": ""{deadlineDate}"",
                            ""LetterDate"": ""{letterDate}"",
                            ""LetterNumber"": ""{letterNumber}"",
                                    ""ClearInfo"": {{
                                    ""ClearedBankCode"": {clearedBankCode},
                                    ""ClearedBranch"": ""{clearedBranch}"",
                                    ""ClearedDate"": ""{clearedDate}"",
                                    ""ClearedType"": {clearedType}
                                                   }}
                                           }},
                        ""RequestInfo"": ""{requestInfo}""
                      }}";
        }

        public static IEnumerable<object[]> TestData;
        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //DataForValidRequest
               // new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               //, "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") }

                //bankCode
                new object[] {GenerateDataModel(47001, 5, "IR520570020102000142136001", "0020220019", "14000416",new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

                //IBAN
                new object[] {GenerateDataModel(47001, 57, "IR520570020102000", "0020220019", "14000416", new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },
                new object[] {GenerateDataModel(47001, 5, "", "0020220019", "14000416", new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

                //Serial
                new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "002022", "14000416", new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },
                new object[] {GenerateDataModel(47001, 5, "IR520570020102000142136001", " ", "14000416", new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

                //BouncedDate
                new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", " ", new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

                //BouncedReason
                new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", null
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

                //BranchBounced
                new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               , "020", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },
                new object[] {GenerateDataModel(47001, 5, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               , " ", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

                //BranchOrigin
                new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               , "02017", "020", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },
                new object[] {GenerateDataModel(47001, 5, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               , "02017", " ", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

                //CurrencyCode
                new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               , "02017", "02017 ", 1, " ", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128") },

               //DeadlineDate
               new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, " ", " ", " ", 1, " ", " ", 1, "9151711128") },

               //RequestInfo
               new object[] {GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int>{ 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, " ") }
                };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidRequest_ESBThrowException(string testData)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_ESBSuccessResponse()
        {
            var testData = GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int> { 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 12, " ", " ", 1, "9151711128");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "SOAPAction");
            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.True(DispatcherMessage.SecondaryBodyBytes.Any());
        }
        [Fact]
        public async Task Mediator_ValidData_SamaChequeSuccessResponse()
        {
            var testData = GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int> { 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                     <s:Body>
                                                     <EditChequeResponse xmlns=""http://tempuri.org/"">
                                                     <EditChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                     <a:ErrorList/>
                                                     <a:IsValid>true</a:IsValid>
                                                     <a:RequestDateTime>2021-07-12T15:54:51.6733098+04:30</a:RequestDateTime>
                                                     <a:RequestInfo>9151711128</a:RequestInfo>
                                                     <a:ReturnValue>true</a:ReturnValue>
                                                     </EditChequeResult>
                                                     </EditChequeResponse>
                                                     </s:Body>
                                                    </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1", response);
            Assert.Contains("RequestInfo : 9151711128", response);
        }
        [Fact]
        public async Task Mediator_SamaChequeFailedResponse_RsCode1651()
        {
            DispatcherMessage.EndPointResponse = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                     <s:Body> 
                                      <EditChequeResponse xmlns=""http://tempuri.org/"">  
                                       <EditChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">       
                                            <a:ErrorList>        
                                                <a:Error>       
                                                      <a:ErrorCode>chq406</a:ErrorCode>              
                                                      <a:Field>Serial</a:Field>                  
                                                </a:Error>                   
                                                <a:Error>                     
                                                      <a:ErrorCode>chq408</a:ErrorCode>                         
                                                      <a:Field>BranchOrigin</a:Field>                               
                                                </a:Error>                               
                                                <a:Error>                                
                                                      <a:ErrorCode>chq408</a:ErrorCode>                                      
                                                      <a:Field>BranchBounced</a:Field>                                         
                                                </a:Error>                                            
                                                <a:Error>                                            
                                                      <a:ErrorCode>chq409</a:ErrorCode>                                                  
                                                      <a:Field>DeadlineDate</a:Field>                                                       
                                                   </a:Error>                                                       
                                                <a:Error>                                                         
                                                      <a:ErrorCode>chq409</a:ErrorCode>                                                             
                                                      <a:Field>BouncedDate</a:Field>                                                                  
                                                </a:Error>                                                                    
                                                <a:Error>                                                                     
                                                      <a:ErrorCode>chq413</a:ErrorCode>                                                                          
                                                      <a:Field>CurrencyCode</a:Field>                                                                               
                                                </a:Error>                                                                                
                                                <a:Error>                                                                                 
                                                      <a:ErrorCode>chq411</a:ErrorCode>                                                                                      
                                                      <a:Field>BouncedReason</a:Field>                                                                                           
                                                </a:Error>                                                                                            
                                            </a:ErrorList>                                                                                             
                                            <a:IsValid>false</a:IsValid >                                                                                                  
                                            <a:RequestDateTime>2021-07-11T09:14:38.5003438+04:30</a:RequestDateTime>                                                                                                             
                                            <a:RequestInfo>12131</a:RequestInfo>                                                                                                                   
                                          <a:ReturnValue>false</a:ReturnValue>                                                                                                                        
                                        </EditChequeResult>                                                                                                                        
                                      </EditChequeResponse>                                                                                                                        
                                     </s:Body>
                                    </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1651", response);
            Assert.Contains("RequestInfo : 12131", response);
        }
        [Fact]
        public async Task Mediator_NotSendIdCheque_ThrowMediatorException()
        {
            var testData = GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int> { 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditCheque.IdCheque");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_NotSendChannelKind_ThrowMediatorException()
        {
            var testData = GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int> { 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditCheque.ChannelKind");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_NotSendCurrencyRate_ThrowMediatorException()
        {
            var testData = GenerateDataModel(47001, 57, "IR520570020102000142136001", "0020220019", "14000416", new List<int> { 402 }
               , "02017", "02017", 1, "IRR", 1, "14000416", " ", " ", 1, " ", " ", 1, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditCheque.CurrencyRate");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
