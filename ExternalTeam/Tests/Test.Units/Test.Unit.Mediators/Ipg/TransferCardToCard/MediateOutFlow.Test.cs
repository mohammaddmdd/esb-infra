//using Test.Unit.Infrastructure;
//using Xunit;
//using Test.Unit.Mediators.Ipg.TransferCardToCard.Builders.ResponseModelBuilder;
//using System.Threading.Tasks;
//using Test.Unit.Shared.Models;
//using ServiceBus.ApiGateway.Core.Business.TransactionModels;
//using Newtonsoft.Json;

//namespace Test.Unit.Mediators.Ipg.TransferCardToCard
//{
//    public class MediateOutFlow : MediatorInitializer<Mediator.IpgApi.TransferCardToCard.Mediator>
//    {
//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
//        {
//            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new TransferCardTransaction() });
//            DispatcherMessage.IsSuccessStatusCode = false;       
//            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.False(DispatcherMessage.IsSuccessStatusCode);
//        }
//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
//        {
//            DispatcherMessage.Transactions.Add(new Transaction { TransactionObject = new TransferCardTransaction() });
//            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
//            Assert.Null(actual.ErrorList);
//            Assert.True(DispatcherMessage.IsSuccessStatusCode);            
//        }
//    }
//}