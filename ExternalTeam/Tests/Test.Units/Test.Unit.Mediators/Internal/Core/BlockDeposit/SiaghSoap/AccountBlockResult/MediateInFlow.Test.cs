using System;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockResult.Builders;
using System.Threading.Tasks;
using Mediator.Ex.In.Ahkam.AccountBlock.Result.Shared;
using Test.Unit.Shared.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using FluentAssertions;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockResult.Models;
using System.Net;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountBlock.Result.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }
            
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.BLOCKDEPOSITAMOUNT", inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.EndPointResponse);            
            Assert.Equal(AhkamConsts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(HttpStatusCode.OK,DispatcherMessage.StatusCode);            
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.UnSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidModel_UnSuccessInflow(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.BLOCKDEPOSITAMOUNT", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Ahkam", ((MediatorException)ex).RsCode.ToString());
                Assert.Equal("به علت بروز مشکل عملیات شما انجام نشد", resultMessage.FaMessage);
            }
        }
    }
}
