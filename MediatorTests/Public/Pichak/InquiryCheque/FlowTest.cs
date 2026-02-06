using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.InquiryCheque
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.InquiryCheque.Mediator>
    {
        public Mediator.Pichak.HeaderCalculator.Mediator HeaderCalculator =>
        (Mediator.Pichak.HeaderCalculator.Mediator)Activator.CreateInstance(typeof(Mediator.Pichak.HeaderCalculator.Mediator));

        public FlowTest()
        {
            var callerTerminalName = "internetBank|001";
            var callerBranchCode = "123456";
            var callerBranchUserName = "";
            var customerAuthStatus = "0";
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"callerTerminalName",new []{ callerTerminalName } },
                {"callerBranchCode",new []{ callerBranchCode } },
                {"callerBranchUserName",new []{ callerBranchUserName } },
                {"customerAuthStatus",new []{ customerAuthStatus } }
            };
            DispatcherMessage.ResponseHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            DispatcherMessage.SetExtraValue("CustomerDetails", "{\"RsCode\":1,\"Message\":\"عمليات با موفقيت انجام شد\",\"IsSuccess\":true,\"ResultData\":{\"CustomerType\":\"RealCustomer\",\"FirstName\":\"ناصر\",\"LastName\":\"عباسي\",\"FatherName\":\"عبدالله\",\"NationalCode\":\"0063090597\",\"BirthDate\":\"1360/11/02\",\"BirthCertificateNumber\":null,\"BirthCertificateSerialNumber\":\"ا86170647\",\"Address\":\"محل کار - تهران - تهران - ننن -   پلاک 2\",\"PostalCode\":\"1234567890\",\"Shahab\":\"1000000063090596\",\"GenderType\":\"MALE\",\"CreateBranchCode\":\"201\",\"CreateDate\":\"1399/11/08\",\"EparchyCode\":\"99999\",\"ApproveDate\":\"1400/04/22\",\"ApproveType\":\"MANUALLY\",\"AddressType\":\"WORK\",\"ProvinceCode\":\"08\",\"Nationality\":null,\"ValidateCustomer\":\"NOTSENDED\",\"BirthCityName\":\"99999\",\"BirthCountry\":null,\"CityName\":\"تهران\",\"UniversalId\":null,\"CellPhoneNumber\":\"09122477551\",\"PhoneNo\":\"02122822705\",\"IdentificationDocumentNumber\":null,\"IdentificationDocumentType\":null,\"CustomerId\":\"142131\"}}");
            DispatcherMessage.SetExtraValue("InquiryChequeRequest", "{\"SayadId\":\"1748990000296735\",\"BankCode\":100,\"NationalId\":\"0063090597\"}");
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", "0internetbank1234567");


        }
        public Mediator.Pichak.InquiryCheque.Start.Mediator InquiryChequeStart =>
              (Mediator.Pichak.InquiryCheque.Start.Mediator)Activator.CreateInstance(
                  typeof(Mediator.Pichak.InquiryCheque.Start.Mediator));

        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""BankCode"":"""",""SayadId"":""8987990000010740"",,""NationalId"":""10861665755""}"},
            new object[] {@"{""BankCode"":""1"",""SayadId"":"""",,""NationalId"":""10861665755""}"},
            new object[] {@"{""BankCode"":""1"",""SayadId"":""8987990000010740"",,""NationalId"":""""}"},
            new object[] {@"{""BankCode"":""1"",""SayadId"":""8987990000010740"",,""NationalId"":""08153ss64903""}"},

        };

        [Fact]
        public async Task MediatorWithCorrectRequest_ReturnSuccessfulResult()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.InquiryCheque");
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""sayadId"":""1748990000296735"",""BankCode"":""100"",""NationalId"":""5966017975""}");
            await InquiryChequeStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""sayadId"":""8987990000010740"",""shahabId"":""1000000011146124"",""idType"":""1"",""idCode"":""0011146125""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""sayadId"": ""8987990000010740"",
                                                    ""branchCode"": ""5702026"",
                                                    ""bankCode"": ""57"",
                                                    ""amount"": 100,
                                                    ""dueDate"": ""13990905"",
                                                    ""description"": ""ØªÙØ¶ÛØ­Ø§Øª ÚÚ©"",
                                                    ""serialNo"": ""1230060"",
                                                    ""fromIban"": ""IR350570020202000044113001"",
                                                    ""currency"": 1,
                                                    ""chequeStatus"": 1,
                                                    ""chequeType"": 1,
                                                    ""chequeMedia"": 1,
                                                    ""blockStatus"": 0,
                                                    ""guaranteeStatus"": 1,
                                                    ""locked"": 0,
                                                    ""chequeOwners"": [
                                                    {
                                                        ""idCode"": ""0011146125"",
                                                        ""idType"": 1,
                                                        ""name"": ""Ø³ÛØ¯Ù Ø±ÙØ´ÙÚ© Ø±Ø¶ÙÛ""
                                                    }
                                                    ],
                                                    ""chequeSigner"": [
                                                    {
                                                        ""name"": ""حسين دوست محمدي "",
                                                        ""legalStamp"": ""0""
                                                    }
                                                    ],
                                                    ""lockerBankCode"": ""57"",
                                                    ""lockerBranchCode"": ""5702026""
                                                }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Pichak.InquiryCheque");
            await HeaderCalculator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await InquiryChequeStart.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }
    }
}
