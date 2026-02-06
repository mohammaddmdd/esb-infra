using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.RequestModelBuilder.ExceptionsProperties;
using Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.InsertVosoli.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.ValueToken], DispatcherMessage.RequestHeaders["_token_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer], DispatcherMessage.RequestHeaders["_token_issuer_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.ScProductId], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scProductId").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions[ConstVariables.ScApiKey], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scApiKey").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.Bank, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_bank").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.PayDate, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_pay_date").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.BillId, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_bill_id").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.PaymentId, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_payment_id").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.RefCode, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_ref_code").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.Branch, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_branch").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.ChannelType, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_channel_type").Single().Value);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.SendDate, DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "p_send_date").Single().Value);
        }

        [Theory]
        [MemberData(nameof(Bank.InvalidModel), MemberType = typeof(Bank))]
        public async Task MediateInFlow_GenerateInvalidBank_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(BillId.InvalidModel), MemberType = typeof(BillId))]
        public async Task MediateInFlow_GenerateInvalidBillId_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(PaymentId.InvalidModel), MemberType = typeof(PaymentId))]
        public async Task MediateInFlow_GenerateInvalidPaymentId_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(RefCode.InvalidModel), MemberType = typeof(RefCode))]
        public async Task MediateInFlow_GenerateInvalidRefCode_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(Branch.InvalidModel), MemberType = typeof(Branch))]
        public async Task MediateInFlow_GenerateInvalidBranch_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(ChannelType.InvalidModel), MemberType = typeof(ChannelType))]
        public async Task MediateInFlow_GenerateInvalidChannelType_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(PayDate.InvalidModel), MemberType = typeof(PayDate))]
        public async Task MediateInFlow_GenerateInvalidPayDate_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(SendDate.InvalidModel), MemberType = typeof(SendDate))]
        public async Task MediateInFlow_GenerateInvalidSendDate_UnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[ConstVariables.ValueToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions[ConstVariables.ScProductId] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions[ConstVariables.ScApiKey] = RandomGenerator.StringMaker.Get();
        }
    }
}