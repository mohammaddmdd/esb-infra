using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.BillCharge.Charity.ReverseCharityPayment
{
    public class FlowTest : MediatorInitializer<Mediator.Charging.ReverseCharityPayment.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.Client.CIFNickname = "abcdef";
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""13980825"",""RequestTime"":""235025""}"},
            new object[] {@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""9202101125555555555"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""45t5"",""RequestTime"":""235025""}"},
            new object[] {@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""9202101125555555555"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""13980825"",""RequestTime"":""45t5""}"},
            new object[] {@"{""ClientGuid"":""9202101125555555555"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""13980825"",""RequestTime"":""45t5""}"},
        

        };
        [Fact]
        public async Task WithValidData_MediatorReturnSuccessResult()
        {
            var referenceNo = Faker.RandomNumber.Next(1, 5000);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""92021011212033334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""13980825"",""RequestTime"":""235025""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":""switch4283523852938652837562"",""RsCode"":""00"",""Error"":null,""CompanyName"":""ستاد اربعین حسینی"",""TerminalType"":""59"",""ChargeType"":""2"",""ReferenceNo"":""199883495712"",""Amount"":""10000"",""CompanyNameEn"":""Arbaein Hosseini"",""ReceiveDt"":""2021-04-21"",""PAN"":""502223459834573845"",""CompanyCode"":""989"",""TraceNo"":""345345""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task WithInvalidData_MediatorReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""9202101125555555555"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""13980825"",""RequestTime"":""235025""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":null,""RsCode"":""01"",""Error"":""خطا""}";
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
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""92021011212033334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""13980825"",""RequestTime"":""235025""}");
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
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E7f6f39fbef1648aea1d294aeb039a2c1-20210417181840484-3599"",""ClientGuid"":""92021011212033334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""12342321"",""RequestDate"":""13980825"",""RequestTime"":""235025""}");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, 0);
        }
    }
}
