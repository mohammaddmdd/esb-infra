using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Ipg.GetCardInformation.Builders.ResponseModelBuilder;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Mediator.IpgApi.GetCardInformation;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;

namespace Test.Unit.Mediators.Ipg.GetCardInformation
{
    public class MediateOutFlow : MediatorInitializer<Mediator.IpgApi.GetCardInformation.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new TransferCardTransaction() });
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);                       
            Assert.False(DispatcherMessage.IsSuccessStatusCode);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {           
            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new TransferCardTransaction() });
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);            
            Assert.Null(actual.ErrorList);
            Assert.True(DispatcherMessage.IsSuccessStatusCode);
        }
    }
}
