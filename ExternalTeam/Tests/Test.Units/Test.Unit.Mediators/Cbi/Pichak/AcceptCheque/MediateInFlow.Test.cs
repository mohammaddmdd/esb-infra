using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.Properties;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders;
using Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.RequestModels;
using Mediator.Pichak.AcceptCheque.Models;
using AcceptProperty = Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.Properties.Accept;
using Test.Unit.Shared.Generators;
using FluentAssertions;


namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pichak.AcceptCheque.Mediator>
    {

        #region PrivateFields
        private readonly RequestHeaderBuilder _requestHeaderBuilder;
        private readonly RequestResponseBuilder _requestResponseBuilder;
        #endregion       

        #region Constructor
        public MediateInFlowTest()
        {
            _requestHeaderBuilder = new RequestHeaderBuilder();
            _requestResponseBuilder = new RequestResponseBuilder();
        }
        #endregion

        [Theory, MemberData(nameof(SayadId.InvalidModel), MemberType = typeof(SayadId))]
        public void MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => Execute(inputTest);

        [Theory,MemberData(nameof(AcceptProperty.InvalidModel), MemberType = typeof(AcceptProperty))]
        public void MediateInFlow_GenerateInvalidAccept_ThrowsException(InputTest inputTest) => Execute(inputTest);

        [Theory, MemberData(nameof(AcceptDescription.InvalidModel), MemberType = typeof(AcceptDescription))]
        public void MediateInFlow_GenerateInvalidAcceptDescription_ThrowsException(InputTest inputTest) => Execute(inputTest);

        [Theory, MemberData(nameof(Acceptor.InvalidModel), MemberType = typeof(Acceptor))]
        public void MediateInFlow_GenerateInvalidAcceptor_ThrowsException(InputTest inputTest) => Execute(inputTest);

        [Theory, MemberData(nameof(AcceptorAgent.InvalidModel), MemberType = typeof(AcceptorAgent))]
        public void MediateInFlow_GenerateInvalidAcceptorAgent_ThrowsException(InputTest inputTest) => Execute(inputTest);

        [Theory, MemberData(nameof(AcceptDate.InvalidModel), MemberType = typeof(AcceptDate))]
        public void MediateInFlow_GenerateInvalidAcceptDate_ThrowsException(InputTest inputTest) => Execute(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions["PichakBatchBouncedMaxCustomerCount"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakBatchBouncedMaxCustomerCount"];
            _requestHeaderBuilder.BuildPichakHeaders(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", RandomGenerator.StringMaker.Get(10));
            DispatcherMessage.ApiOptions["PichakUserName"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakUserName"];
            DispatcherMessage.ApiOptions["PichakPassword"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakPassword"];
            DispatcherMessage.ApiOptions["PichakCertificate"] = SystemSettings.RequestManagerOptions.MediatorOptions["PichakCertificate"];

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();

            var expectedRequestData = _requestResponseBuilder.CreateSuccessful(BaseRequestModelBuilder.ValidModel);

            try
            {
                actual.Should().BeEquivalentTo(expectedRequestData);
                Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
                Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"));
                Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerTerminalName"));
                Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerBranchCode"));
                Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("callerBranchUserName"));
                Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("customerAuthStatus"));
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region PrivateMethod
        internal async void Execute(InputTest inputTest)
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
        #endregion

    }
}
