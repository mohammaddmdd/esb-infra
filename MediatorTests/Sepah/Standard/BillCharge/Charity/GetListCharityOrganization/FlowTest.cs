using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Charging.GetListCharityOrganization
{

    public class FlowTest : MediatorInitializer<Mediator.Charging.GetListCharityOrganization.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.Client.CIFNickname = "abcdef";
        }

        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] { @"{""ClientGuid"":""""}" } 
        };

    

        [Fact]
        public async Task WithValidData_MediatorReturnSuccessResult()
        {
            

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientGuid"":""139901012050453334445555555555"" }");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":""switch4283523852938652837562"",""RsCode"":""00"",""Error"":null,""CompanyList"":[{""CompanyNameEn"":""Arbaein Hosseini"",""CompanyName"":""ستاد اربعین حسینی"",""CompanyCode"":""989""}]}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task WithInvalidData_MediatorReturnUnsuccessResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientGuid"":""0453334445555555555"" }");

            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":null,""RsCode"":""01"",""Error"":""خطا""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task WithExpiredToken_MediatorIndexMustBackToGetToken()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientGuid"":""139901012050453334445555555555"" }");
            DispatcherMessage.SetExtraValue("BillChargeToken", "TestToken");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Guid"":null,""RsCode"":""01"",""Error"":""Forbidden""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, 0);
        }

        [Fact]
        public async Task WithTokenIsEmpty_MediatorIndexMustBackToGetToken()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ClientGuid"":""139901012050453334445555555555"" }");
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, 0);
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

    }
}

