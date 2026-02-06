//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using System;
//using System.Text;
//using System.Threading.Tasks;
//using Test.Unit.Infrastructure;
//using Test.Unit.Mediators.Ipg.TransferCardToCard.Builders.RequestModelBuilder.Properties;
//using Test.Unit.Mediators.Ipg.TransferCardToCard.Builders.RequestModelBuilder;
//using Test.Unit.Shared.Models;
//using Xunit;


//namespace Test.Unit.Mediators.Ipg.TransferCardToCard
//{
//    public class MediateInflow : MediatorInitializer<Mediator.IpgApi.TransferCardToCard.Mediator>
//    {
//        [Theory]
//        [MemberData(nameof(SourceCardNumber.InvalidModel), MemberType = typeof(SourceCardNumber))]
//        public async Task MediateInFlow_GenerateInvalidSourceCardNumber_ThrowsException(InputTest inputTest)
//        {
//            try
//            {
//                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);              
//                Assert.False(actual.IsSuccess);               
//            }
//        }
//        [Theory]
//        [MemberData(nameof(ClientMobileNumber.InvalidModel), MemberType = typeof(ClientMobileNumber))]
//        public async Task MediateInFlow_GenerateInvalidClientMobileNumber_ThrowsException(InputTest inputTest)
//        {
//            try
//            {
//                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);                
//                Assert.False(actual.IsSuccess);                
//            }
//        }
//        [Theory]
//        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
//        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.True(DispatcherMessage.IsSuccessStatusCode);           
//        }
//    }
//}
