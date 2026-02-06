using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Builders.RequestModelBuilder.ExceptionsProperties;
using Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Models;
using Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Mediator>
    {
        #region Private Fields

        private readonly string _ott;

        #endregion

        #region Constructor

        public MediateInFlow()
        {
            _ott = RandomGenerator.StringMaker.Get();
        }

        #endregion

        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[ConstVariables.Wallet] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ScProductId] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions[ConstVariables.ScApiKey] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] = RandomGenerator.StringMaker.GetNumeric(1);
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("PodIpgOtt", _ott);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_issuer_"][0], DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer]);
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_"][0], BaseRequestModelBuilder.ValidModel.Token);
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyOtt][0], _ott);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scProductId").Single().Value, DispatcherMessage.ApiOptions[ConstVariables.ScProductId]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scApiKey").Single().Value, DispatcherMessage.ApiOptions[ConstVariables.ScApiKey]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "wallet").Single().Value, DispatcherMessage.ApiOptions[ConstVariables.Wallet]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "invoiceId").Single().Value, BaseRequestModelBuilder.ValidModel.InvoiceId);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "forceDelegation").Single().Value, BaseRequestModelBuilder.ValidModel.ForceDelegation.ToSafeString());
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "delegatorId").Select(x => x.Value).ToList(), BaseRequestModelBuilder.ValidModel.DelegatorIds);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "delegationHash").Select(x => x.Value).ToList(), BaseRequestModelBuilder.ValidModel.DelegationHashes);
        }

        [Theory]
        [MemberData(nameof(InvoiceId.InvalidModel), MemberType = typeof(InvoiceId))]
        public async Task MediateInFlow_GenerateInvalidInvoiceId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                DispatcherMessage.SetExtraValue(ConstVariables.KeyOtt, _ott);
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
        [MemberData(nameof(Token.InvalidModel), MemberType = typeof(Token))]
        public async Task MediateInFlow_GenerateInvalidToken_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(BaseRequestModelBuilder.InvalidOttValue), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateOutFlow_NullExtraValueOtt_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            DispatcherMessage.SetExtraValue("PodIpgOtt", inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyOtt][0], inputTest.RequestBody);
        }
    }
}
