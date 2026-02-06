using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryOrder.Shared;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryOrder.Builders.Properties;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryOrder.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order.Mediator>
    {
        [Theory]
        [MemberData(nameof(IsReal.InvalidModel), MemberType = typeof(IsReal))]
        public async Task MediateInFlow_GenerateInvalidIsReal_ThrowsException(InputTest inputTest)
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
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(errorPath, actual.ErrorList.Select(x => x.ParamPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(OrderConsts.JsonContentType, DispatcherMessage.ContentType);
            var podInput = DispatcherMessage.GetExtraValue<string>($"{OrderConsts.Request}-{OrderConsts.DigitalMediatorName}");
            Assert.NotEmpty(podInput);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountNumber"), podInput.GetJsonStrPropValue("Iban"));

        }
    }
}
