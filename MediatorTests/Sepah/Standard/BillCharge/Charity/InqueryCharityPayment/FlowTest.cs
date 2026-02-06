using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.BillCharge.Charity.InqueryCharityPayment
{
    public class FlowTest : MediatorInitializer<Mediator.Charging.InqueryCharityPayment.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.Client.CIFNickname = "abcdef";
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""ClientGuid"":"""",""Amount"":""10000"",""CompanyCode"":""1935"",TerminalType"":""02""}"},
            new object[] {@"{""ClientGuid"":""92021011212073334445555555555"",""Amount"":"""",""CompanyCode"":""1935"",TerminalType"":""02""}"},
            new object[] {@"{""ClientGuid"":""92021011212073334445555555555"",""Amount"":""10000"",""CompanyCode"":"""",TerminalType"":""02""}"},
            new object[] {@"{""ClientGuid"":""92021011212073334445555555555"",""Amount"":""10000"",""CompanyCode"":""1935"",TerminalType"":""""}"},

        };
        [Fact]
        public async Task WithValidData_MediatorReturnSuccessResult()
        {
            var referenceNo = Faker.RandomNumber.Next(1, 5000);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientGuid"":""92021011212073334445555555555"",""Amount"":""10000"",""CompanyCode"":""1935"",""TerminalType"":""02""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":""omidin20210529133800804021"",""RsCode"":""00"",""Error"":null,""CompanyName"":""خيريه محک"",""TerminalType"":""2"",""Amount"":""100000"",""CompanyNameEn"":""Mahak"",""ReceiveDt"":""2021‐05‐29 18:10:00"",""CompanyCode"":""972"",""ProductId"":""4""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task WithInvalidData_MediatorReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientGuid"":""55555555"",""Amount"":10000,""CompanyCode"":1935,""TerminalType"":""02""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":null,""RsCode"":""2"",""Error"":""سازمان 980با نوع96:کمک به خیریه یافت نشد""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task WithExpiredToken_MediatorIndexMustBackToGetToken()
        {
            var referenceNo = Faker.RandomNumber.Next(1, 5000);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""9202103334445555555555"",""PAN"":""502229******7668"",""Amount"":10000,""CompanyCode"":1935,""TraceNo"":""569823"",""ReferenceNo"":""" + referenceNo + @""",""BranchIndex"":""1426"",""RegionIndex"":""693"",""RequestDate"":""13980825"",""RequestTime"":""235025"",""TerminalType"":""02""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":null,""RsCode"":""01"",""Error"":""Forbidden""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, 0);
        }

        [Fact]
        public async Task WhenTokenIsEmpty_MediatorIndexMustBackToGetToken()
        {
            var referenceNo = Faker.RandomNumber.Next(1, 5000);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""9202103334445555555555"",""PAN"":""502229******7668"",""Amount"":10000,""CompanyCode"":1935,""TraceNo"":""569823"",""ReferenceNo"":""" + referenceNo + @""",""BranchIndex"":""1426"",""RegionIndex"":""693"",""RequestDate"":""13980825"",""RequestTime"":""235025"",""TerminalType"":""02""}");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, 0);
        }
    }
}
