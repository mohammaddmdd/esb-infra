using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Pichak.BatchBouncedStatusInquiry.Builders.RequestModels;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Test.Unit.Mediators.Cbi.Pichak.BatchBouncedStatusInquiry
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pichak.BatchBouncedStatusInquiry.Mediator>
    {
        #region PrivateFields

        private readonly RequestHeaderBuilder _requestHeaderBuilder;

        #endregion       

        #region Constructors

        public MediateInFlowTest()
        {
            _requestHeaderBuilder = new RequestHeaderBuilder();
        }

        #endregion            

        [Theory]
        [MemberData(nameof(RequestModelBuilder.InFlowInvalidData), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidData_ThrowsException(InputTest inputTest)
        {
            try
            {
                _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_validData_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions["PichakBatchBouncedMaxCustomerCount"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakBatchBouncedMaxCustomerCount"];
            _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", RandomGenerator.StringMaker.Get(10));
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerTerminalName"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerBranchCode"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerBranchUserName"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("customerAuthStatus"));
        }
    }
}
