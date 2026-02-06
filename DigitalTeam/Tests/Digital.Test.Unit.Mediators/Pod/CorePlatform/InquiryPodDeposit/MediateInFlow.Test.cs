using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.InquiryPodDeposit.Builders.RequestModelBuilders;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.InquiryPodDeposit
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Mediator>
    {

        #region PrivateMetohd
        private void SetApiValues()
        {
            DispatcherMessage.ApiOptions["Dgt-Siagh-Token"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Dgt-PodCorePlatformInquiryPodDeposit-TokenIssuer"] = RandomGenerator.StringMaker.Get();
        }
        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlowSuccess(InputTest inputTest)
        {
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], BaseRequestModelBuilder.ValidModel.Iban.Replace("IR", ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["cardNumber"], BaseRequestModelBuilder.ValidModel.CardNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["depositNumber"], BaseRequestModelBuilder.ValidModel.DepositNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["cellPhoneNumber"], BaseRequestModelBuilder.ValidModel.CellPhoneNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["nationalCode"], BaseRequestModelBuilder.ValidModel.PersonCode);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["userId"], BaseRequestModelBuilder.ValidModel.UserId);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.EmptyModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_RequestAllProperty_Empty(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetApiValues();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.RsCode, RsCodeResource.WrongInputParameters.ToSafeInt());
                Assert.True(actual.ErrorList.Where(e => e.Code == RsCodeResource.OnePrarameterIsMandatory.ToSafeInt()).Count() == 6);
            }
        }
    }
}
