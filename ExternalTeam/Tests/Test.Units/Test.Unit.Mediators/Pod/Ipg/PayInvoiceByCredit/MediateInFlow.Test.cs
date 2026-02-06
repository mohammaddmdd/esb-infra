using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodIpg.PayInvoiceByCredit.Mediator>
    {
        [Theory]
        [MemberData(nameof(InvoiceId.InvalidModel), MemberType = typeof(InvoiceId))]
        public async Task MediateInFlow_GenerateInvalidSize_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions["PodIpgToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"];
            DispatcherMessage.StaticValues["PodIpgTokenIssuer"] = "1";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("invoiceId", DispatcherMessage.EndPointModel.QueryStrings.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_ott_", DispatcherMessage.RequestHeaders.Keys);
            Assert.NotNull("_ott_");
        }
    }
}