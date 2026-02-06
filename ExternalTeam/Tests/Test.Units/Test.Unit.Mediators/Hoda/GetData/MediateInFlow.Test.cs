using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Hoda.GetData.Shared;
using Mediator.Ex.Hoda.GetData.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Hoda.GetData.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Hoda.GetData.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Hoda.GetData
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Hoda.GetData.Mediator>
    {
        [Theory]
        [MemberData(nameof(AuthAssertion.InvalidModel), MemberType = typeof(AuthAssertion))]
        public async Task MediateInFlow_GenerateInvalidAuthAssertion_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(SpReqId.InvalidModel), MemberType = typeof(SpReqId))]
        public async Task MediateInFlow_GenerateInvalidSpReqId_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RefId.InvalidModel), MemberType = typeof(RefId))]
        public async Task MediateInFlow_GenerateInvalidRefId_ThrowsException(InputTest inputTest)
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

        /// <summary>
        /// this method return success result of inflow method of Mediator
        /// </summary>
        /// <param name="inputTest"></param>
        /// <returns></returns>

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidInputRequest_SuccessResultInflow(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.MultipartContents);
        }

        #region PRIVATE METHODS

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add(HodaGetDataConst.HodaSpPassword, SystemSettings.RequestManagerOptions.MediatorOptions[HodaGetDataConst.HodaSpPassword]);

            dispatcherMessage.ApiOptions.Add(HodaGetDataConst.GsbUsername, SystemSettings.RequestManagerOptions.MediatorOptions[HodaGetDataConst.GsbUsername]);

            dispatcherMessage.ApiOptions.Add(HodaGetDataConst.GsbPassword, SystemSettings.RequestManagerOptions.MediatorOptions[HodaGetDataConst.GsbPassword]);

            DispatcherMessage.ApiOptions.Add("HodaUseGsb", "false");
        } 

        #endregion
    }
}
