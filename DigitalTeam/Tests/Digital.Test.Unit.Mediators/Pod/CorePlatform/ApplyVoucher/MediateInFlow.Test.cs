using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher.Builders.RequestModelBuilders;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Digital.Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodIpg.ApplyVoucher.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_ott_", DispatcherMessage.RequestHeaders.Keys);
            Assert.NotNull("_ott_");
        }

        [Theory]
        [MemberData(nameof(InvoiceId.InvalidModel), MemberType = typeof(InvoiceId))]
        public async Task MediateInFlow_GenerateInvalidInvoiceId_ThrowsException(InputTest inputTest)
        {
            try
            {
                AddApiOptions(DispatcherMessage);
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
        [MemberData(nameof(InvoiceId.InvalidModel), MemberType = typeof(InvoiceId))]
        public async Task MediateInFlow_GenerateInvalidVoucherHash_ThrowsException(InputTest inputTest)
        {
            try
            {
                AddApiOptions(DispatcherMessage);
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

        #region private methods
        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions["PodIpgToken"] = RandomGenerator.StringMaker.Get();
            dispatcherMessage.StaticValues["PodIpgTokenIssuer"] = RandomGenerator.StringMaker.GetNumeric(3);
            dispatcherMessage.StaticValues["UseTokenFromConfig"] = "true";
            dispatcherMessage.ApiOptions["_ott_"] = RandomGenerator.StringMaker.Get();
        }
        #endregion
    }
}
