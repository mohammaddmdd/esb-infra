using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.SamaCheque.AddCheque.Models;
using Newtonsoft.Json.Linq;

namespace MediatorTests.Public.SamaCheque.AddCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.AddCheque.Mediator>
    {
        private static string GenerateModel(string reqInfo, long amount, int bankCode, long bouncedAmount, string bouncedDate, List<int> bouncedReason,
            string branchBounced, string branchOrigin, int channelKind, string currencyCode, float currencyRate, string deadlineDate, string iban,
            string letterDate, string letterNumber, string serial, int beneficieryGender, string beneficieryNationalId, int beneficieryPersonType, string beneficieryShahabId,
            int ownerGender, string ownerNationalId, int ownerPersonType, string ownerShahabId)
        {
            return new InputRequest()
            {
                RequestInfo = reqInfo,
                NewCheque = new NewCheque()
                {
                    Beneficiery = new Beneficiery()
                    {
                        Gender = beneficieryGender,
                        NationalId = beneficieryNationalId,
                        PersonType = beneficieryPersonType,
                        ShahabId = beneficieryShahabId
                    },
                    Cheque = new Cheque()
                    {
                        Amount = amount,
                        BankCode = bankCode,
                        BouncedAmount = bouncedAmount,
                        BouncedDate = bouncedDate,
                        BouncedReason = bouncedReason,
                        BranchBounced = branchBounced,
                        BranchOrigin = branchOrigin,
                        ChannelKind = channelKind,
                        CurrencyCode = currencyCode,
                        CurrencyRate = currencyRate,
                        DeadlineDate = deadlineDate,
                        Iban = iban,
                        LetterDate = letterDate,
                        LetterNumber = letterNumber,
                        Serial = serial
                    },
                    Owner = new Owner()
                    {
                        Gender = ownerGender,
                        NationalId = ownerNationalId,
                        PersonType = ownerPersonType,
                        ShahabId = ownerShahabId
                    }
                }
            }.ToJson();
        }

        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //RequestInfo
                new object[] { GenerateModel("", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel(null, 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //BankCode
                new object[] { GenerateModel("14000450", 9000, 5 ,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 570,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //BouncedDate
                new object[] { GenerateModel("14000450", 9000, 57,9000,"",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,null,new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"1400/06/06",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000650",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //BouncedReason
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int>(), "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",null, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //BranchBounced
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "020170", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, null, "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "0201", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //BranchOrigin
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", null,2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "020175",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "0201",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //CurrencyCode
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, null,1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //DeadlineDate
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, null, "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "1400-06-06", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000640", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //IBAN
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", null,
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR10057002010200010111400",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR1005700201020001011140029",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //LetterDate
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                "1400/06/06",null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                "14000690",null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //Serial
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,null,1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"011400045088",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"01140004",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //BeneficieryNationalId
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, null,3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },

                //BeneficieryShahabId
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"",0,"10103905330",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,null,0,"10103905330",2,"2000010103905330" ) },

                //OwnerNationalId
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"",2,"2000010103905330" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,null,2,"2000010103905330" ) },

                //OwnerShahabId
                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"" ) },

                new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,null ) },

                //Valid
                //new object[] { GenerateModel("14000450", 9000, 57,9000,"14000606",new List<int> { 405 }, "02017", "02017",2, "IRR",1, "14000606", "IR100570020102000101114002",
                //null,null,"0114000450",1, "14000450",3,"30000011629714480",0,"10103905330",2,"2000010103905330" ) },               
            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData(string testData)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_WithoutRequestInfo_ThrowMediatorException()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            var request = GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330");

            var jObject = JObject.Parse(request);
            var prop = jObject.SelectToken("RequestInfo");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_WithoutAmount_ThrowMediatorException()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            var request = GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330");

            var jObject = JObject.Parse(request);
            var prop = jObject.SelectToken("NewCheque.Cheque.Amount");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_WithoutChannelKind_ThrowMediatorException()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            var request = GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330");

            var jObject = JObject.Parse(request);
            var prop = jObject.SelectToken("NewCheque.Cheque.ChannelKind");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_WithoutOwnerGender_ThrowMediatorException()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            var request = GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330");

            var jObject = JObject.Parse(request);
            var prop = jObject.SelectToken("NewCheque.Owner.Gender");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330"));

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                       <s:Body>
                                                           <AddChequeResponse xmlns=""http://tempuri.org/"">
                                                               <AddChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                   <a:ErrorList/>
                                                                   <a:IsValid>true</a:IsValid>
                                                                   <a:RequestDateTime>2021-08-15T18:02:53.0189152+04:30</a:RequestDateTime>
                                                                   <a:RequestInfo>9151711128</a:RequestInfo>
                                                                   <a:ReturnValue>58401</a:ReturnValue>
                                                               </AddChequeResult>
                                                           </AddChequeResponse>
                                                       </s:Body>
                                                   </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ReturnValue :58401", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RequestInfo : 9151711128", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Success_WithoutBeneficiery()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            var request = GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330");

            var jObject = JObject.Parse(request);
            var prop = jObject.SelectToken("NewCheque.Beneficiery");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                       <s:Body>
                                                           <AddChequeResponse xmlns=""http://tempuri.org/"">
                                                               <AddChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                   <a:ErrorList/>
                                                                   <a:IsValid>true</a:IsValid>
                                                                   <a:RequestDateTime>2021-08-15T18:02:53.0189152+04:30</a:RequestDateTime>
                                                                   <a:RequestInfo>9151711128</a:RequestInfo>
                                                                   <a:ReturnValue>58401</a:ReturnValue>
                                                               </AddChequeResult>
                                                           </AddChequeResponse>
                                                       </s:Body>
                                                   </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ReturnValue :58401", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RequestInfo : 9151711128", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_SerialFieldError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330"));

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                       <s:Body>
                                                           <AddChequeResponse xmlns=""http://tempuri.org/"">
                                                               <AddChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                   <a:ErrorList>
                                                                       <a:Error>
                                                                           <a:ErrorCode>chq406</a:ErrorCode>
                                                                           <a:Field>Cheque.Serial</a:Field>
                                                                       </a:Error>
                                                                   </a:ErrorList>
                                                                   <a:IsValid>false</a:IsValid>
                                                                   <a:RequestDateTime>2021-08-15T18:32:09.9789274+04:30</a:RequestDateTime>
                                                                   <a:RequestInfo>9151711128</a:RequestInfo>
                                                                   <a:ReturnValue>-1</a:ReturnValue>
                                                               </AddChequeResult>
                                                           </AddChequeResponse>
                                                       </s:Body>
                                                   </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamName : Serial", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamPath : NewCheque.Cheque.Serial", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_FiledsError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330"));

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                      <s:Body>
                                                         <AddChequeResponse xmlns=""http://tempuri.org/"">
                                                            <AddChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                               <a:ErrorList>
                                                                  <a:Error>
                                                                     <a:ErrorCode>chq405</a:ErrorCode>
                                                                     <a:Field>Cheque.IBAN</a:Field>
                                                                  </a:Error>
                                                                  <a:Error>
                                                                     <a:ErrorCode>chq409</a:ErrorCode>
                                                                     <a:Field>Cheque.BouncedDate</a:Field>
                                                                  </a:Error>
                                                                  <a:Error>
                                                                     <a:ErrorCode>chq404</a:ErrorCode>
                                                                     <a:Field>Owner.PersonType</a:Field>
                                                                  </a:Error>
                                                               </a:ErrorList>
                                                               <a:IsValid>false</a:IsValid>
                                                               <a:RequestDateTime>2021-09-29T10:15:51.5011859+03:30</a:RequestDateTime>
                                                               <a:RequestInfo>14000450</a:RequestInfo>
                                                               <a:ReturnValue>-1</a:ReturnValue>
                                                            </AddChequeResult>
                                                         </AddChequeResponse>
                                                      </s:Body>
                                                   </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamName : IBAN", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamPath : NewCheque.Cheque.IBAN", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamName : BouncedDate", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamPath : NewCheque.Cheque.BouncedDate", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamName : PersonType", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ParamPath : NewCheque.Owner.PersonType", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_BusinessError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GenerateModel("14000450", 9000, 57, 9000, "14000606", new List<int> { 405 }, "02017", "02017", 2, "IRR", 1, "14000606", "IR100570020102000101114002",
            null, null, "0114000450", 1, "14000450", 3, "30000011629714480", 0, "10103905330", 2, "2000010103905330"));

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                      <s:Body>
                                                         <AddChequeResponse xmlns=""http://tempuri.org/"">
                                                            <AddChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                               <a:ErrorList>
                                                                  <a:Error>
                                                                     <a:ErrorCode>chq455</a:ErrorCode>
                                                                     <a:Field/>
                                                                  </a:Error>
                                                               </a:ErrorList>
                                                               <a:IsValid>false</a:IsValid>
                                                               <a:RequestDateTime>2021-09-29T10:55:26.987465+03:30</a:RequestDateTime>
                                                               <a:RequestInfo>14000450</a:RequestInfo>
                                                               <a:ReturnValue>73775</a:ReturnValue>
                                                            </AddChequeResult>
                                                         </AddChequeResponse>
                                                      </s:Body>
                                                   </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :3122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ErrorList :null", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
