using Mediator.In.Core.UpdateDDCO.Shared;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.UpdateDDCO.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilder;

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.OutFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expected = inputTest.RequestBody.LoadXml();

            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(expected.Element("endToEndId").Value, actual.GetJsonPropValue("ResultData.EndToEndId"));
            Assert.Equal(expected.Element("creditorName").Value, actual.GetJsonPropValue("ResultData.CreditorName"));
            Assert.Equal(expected.Element("creditorBank").Value, actual.GetJsonPropValue("ResultData.CreditorBank"));
            Assert.Equal(expected.Element("creditorId").Value, actual.GetJsonPropValue("ResultData.CreditorId"));
            Assert.Equal(expected.Element("creditorIban").Value, actual.GetJsonPropValue("ResultData.CreditorIban"));
            Assert.Equal(expected.Element("creditorBranchId").Value, actual.GetJsonPropValue("ResultData.CreditorBranchId"));
            Assert.Equal(expected.Element("debtorBank").Value, actual.GetJsonPropValue("ResultData.DebtorBank"));
            Assert.Equal(expected.Element("debtorName").Value, actual.GetJsonPropValue("ResultData.DebtorName"));
            Assert.Equal(expected.Element("debtorId").Value, actual.GetJsonPropValue("ResultData.DebtorId"));
            Assert.Equal(expected.Element("debtorIban").Value, actual.GetJsonPropValue("ResultData.DebtorIban"));
            Assert.Equal(expected.Element("debtorBranchId").Value, actual.GetJsonPropValue("ResultData.DebtorBranchId"));
            Assert.Equal(expected.Element("amount").Value, actual.GetJsonPropValue("ResultData.Amount"));
            Assert.Equal(expected.Element("requestCollectionDate").Value, actual.GetJsonPropValue("ResultData.RequestCollectionDate"));
            Assert.Equal(expected.Element("transferMoneyBillNumber").Value, actual.GetJsonPropValue("ResultData.TransferMoneyBillNumber"));
            Assert.Equal(expected.Element("Currency").Value, actual.GetJsonPropValue("ResultData.Currency"));
            Assert.Equal(expected.Element("preNotificationDate").Value, actual.GetJsonPropValue("ResultData.PreNotificationDate"));
            Assert.Equal(expected.Element("preNotificationId").Value, actual.GetJsonPropValue("ResultData.PreNotificationId"));
            Assert.Equal(expected.Element("purposeCode").Value, actual.GetJsonPropValue("ResultData.PurposeCode"));
            Assert.Equal(expected.Element("referredDocNumber").Value, actual.GetJsonPropValue("ResultData.ReferredDocNumber"));
            Assert.Equal(expected.Element("additionalInformation").Value, actual.GetJsonPropValue("ResultData.AdditionalInformation"));
            Assert.Equal(expected.Element("state").Value, actual.GetJsonPropValue("ResultData.State"));
            Assert.Equal(expected.Element("mandateRequestId").Value, actual.GetJsonPropValue("ResultData.MandateRequestId"));
            Assert.Equal(expected.Element("maxAmount").Value, actual.GetJsonPropValue("ResultData.MaxAmount"));
            Assert.Equal(expected.Element("fromDate").Value, actual.GetJsonPropValue("ResultData.FromDate"));
            Assert.Equal(expected.Element("toDate").Value, actual.GetJsonPropValue("ResultData.ToDate"));

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInvalidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
