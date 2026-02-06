using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.EventsFire.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Pod.EventsFire.Builders.RequestModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using Newtonsoft.Json;
using Mediator.Ex.Pod.EventsFire.Models;
using FluentAssertions;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.EventsFire
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Pod.EventsFire.Mediator>
    {
        [Theory]
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_GenerateInvalidPrimaryId_ThrowsException(InputTest inputTest)
        {
            try
            {                
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);                
            }
        }

        [Theory]
        [MemberData(nameof(PrimaryIdType.InvalidModel), MemberType = typeof(PrimaryIdType))]
        public async Task MediateInFlow_GenerateInvalidPrimaryIdType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }        

        [Theory]
        [MemberData(nameof(EventName.InvalidModel), MemberType = typeof(EventName))]
        public async Task MediateInFlow_GenerateInvalidEventName_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RecipientInfos.InvalidModel), MemberType = typeof(RecipientInfos))]
        public async Task MediateInFlow_GenerateInvalidRecipientInfos_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidFireId_ThrowsException(InputTest inputTest)
        {           
            try
            {
                DispatcherMessage.ApiOptions.Add("PodToken", SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"]);
                DispatcherMessage.StaticValues["EventsFireIsSyncQueueRequest"] = RandomGenerator.BoolMaker.Get().ToSafeString();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();

            var expectedResult = RequestModelBuilder.CreateSuccess(inputRequest,DispatcherMessage.StaticValues["EventFireId"]);
            actual.Should().BeEquivalentTo(expectedResult);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Contains("apiToken", DispatcherMessage.RequestHeaders.Keys);                        
        }
       
        #region PRIVATE METHODS
        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("PodToken", SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"]);
            dispatcherMessage.StaticValues["EventsFireIsSyncQueueRequest"] = RandomGenerator.BoolMaker.Get().ToSafeString();
            dispatcherMessage.StaticValues["EventFireId"] = RandomGenerator.StringMaker.Get();
        }       
        #endregion
    }
}
