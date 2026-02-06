using Xunit;
using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Ex.In.Ahkam.AccountUnBlock.Result.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.SiaghSoap.AccountUnBlockResult.Helpers;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.SiaghSoap.AccountUnBlockResult.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.SiaghSoap.AccountUnBlockResult.Builders.OutputModelBuilder;
using System.Net;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.SiaghSoap.AccountUnBlockResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountUnBlock.Result.Mediator>
    {
        #region PrivateField

        private readonly OutputDataModelBuilder _outputDataModelBuilder;
        #endregion       

        #region Constructor

        public MediateInFlowTest()
        {
            _outputDataModelBuilder = new OutputDataModelBuilder();
        }

        #endregion  

        [Fact]
        public async Task MediateInFlow_GenerateInvalidModel_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"RESPONSE-{"MEDIATOR.UNBLOCKDEPOSITAMOUNT"}", string.Empty);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Ahkam", ((MediatorException)ex).RsCode.ToString());
                var mediatorException = (MediatorException)ex;
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessfulInflow(InputTest inputTest)
        {
            var strRequest = @"";
            if (string.IsNullOrWhiteSpace(strRequest))
            {
                strRequest = inputTest.RequestBody;
            }

            DispatcherMessage.SetExtraValue($"RESPONSE-{"MEDIATOR.AHKAM.UNBLOCKDEPOSITAMOUNT"}", strRequest);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Null(DispatcherMessage.EndPointResponse);
            Assert.Equal(HttpStatusCode.OK, DispatcherMessage.StatusCode);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.UnSuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidModel_UnSuccessfulInflow(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.UNBLOCKDEPOSITAMOUNT", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Ahkam", ((MediatorException)ex).RsCode.ToString());
                var mediatorException = (MediatorException)ex;
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);

            }
        }
    }
}

