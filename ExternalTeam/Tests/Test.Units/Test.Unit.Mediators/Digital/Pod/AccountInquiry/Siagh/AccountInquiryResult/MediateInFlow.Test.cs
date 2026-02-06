using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Shared;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.Properties;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.Properties.Pod;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models.Pod;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Mediator>
    {
        #region Unsuccess
        [Theory]
        [MemberData(nameof(PodResponseModelBuilder.RecordNotFoundDataModel), MemberType = typeof(PodResponseModelBuilder))]
        public async Task MediateInFlow_GeneratePodUnsuccessRecordNotFound_ThrowsException(InputTest inputTest) => await GeneratePodUnsuccess(inputTest, (int)AhkamRsCode.TheAccountDoesnotExist, "حساب موجود نمیباشد.");
        [Theory]
        [MemberData(nameof(PodResponseModelBuilder.ShebaInvalidDataModel), MemberType = typeof(PodResponseModelBuilder))]
        public async Task MediateInFlow_GeneratePodUnsuccessInvalidShebaNum_ThrowsException(InputTest inputTest) => await GeneratePodUnsuccess(inputTest, (int)AhkamRsCode.TheShebaNumberInvalid, "شماره شبا معتبر نمیباشد.");
        [Theory]
        [MemberData(nameof(PodResponseModelBuilder.RequiredParameterIsNotEnteredDataModel), MemberType = typeof(PodResponseModelBuilder))]
        [MemberData(nameof(PodResponseModelBuilder.OnePrarameterIsMandatoryDataModel), MemberType = typeof(PodResponseModelBuilder))]
        public async Task MediateInFlow_GeneratePodUnsuccessRequiredParameterNotEntered_ThrowsException(InputTest inputTest) => await GeneratePodUnsuccess(inputTest, (int)AhkamRsCode.UnknownError, "پارامتر اجباری وارد نشده است");

        [Theory]
        [MemberData(nameof(PodResponseModelBuilder.UnknownErrorDataModel), MemberType = typeof(PodResponseModelBuilder))]
        public async Task MediateInFlow_GeneratePodUnsuccessOther_ThrowsException(InputTest inputTest) => await GeneratePodUnsuccess(inputTest, (int)AhkamRsCode.UnknownError, inputTest.RequestBody.GetJsonStrPropValue("Message"));

        [Theory]
        [MemberData(nameof(PodResponseModelBuilder.UnhandledModel), MemberType = typeof(PodResponseModelBuilder))]
        [MemberData(nameof(PodResponseModelBuilder.WrongInputModel), MemberType = typeof(PodResponseModelBuilder))]
        [MemberData(nameof(PodResponseModelBuilder.InvalidTokenModel), MemberType = typeof(PodResponseModelBuilder))]
        [MemberData(nameof(PodResponseModelBuilder.IncorrectInputModel), MemberType = typeof(PodResponseModelBuilder))]
        [MemberData(nameof(PodResponseModelBuilder.PermissionDeniedModel), MemberType = typeof(PodResponseModelBuilder))]
        [MemberData(nameof(PodResponseModelBuilder.InvalidDateFormatModel), MemberType = typeof(PodResponseModelBuilder))]
        [MemberData(nameof(PodResponseModelBuilder.IncorrectCurrencyModel), MemberType = typeof(PodResponseModelBuilder))]
        public async Task MediateInFlow_GeneratePodUnsuccessWrong_ThrowsException(InputTest inputTest) => await GeneratePodUnsuccess(inputTest, (int)AhkamRsCode.UnknownError, "به علت بروز مشکل عملیات شما انجام نشد");
        private async Task GeneratePodUnsuccess(InputTest inputTest, int rsCode, string message)
        {
            try
            {
                var podRsCodes = "1122:4,2111:3,3687:0,2323:0,3686:0,1711:0,3684:0,3685:0,1038:0,3064:0*3064,3553:0*3064";
                var inputRequest = BaseRequestModelBuilder.BuildValidModel().ToJson();
                DispatcherMessage.ApiOptions.Add("ExPodDgtRsCodes", podRsCodes);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(rsCode.ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal(message, actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        #endregion
        [Fact]
        public async Task MediateInFlow_GenerateEmptyInput_ThrowException()
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(String.Empty);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(((int)PodRsCodeTypes.UnknownError).ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("خطا در پردازش تراکنش بانکی.", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }


        }
        [Fact]
        public async Task MediateInFlow_GenerateInvalidInput_ThrowException()
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(RandomGenerator.StringMaker.Get());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(((int)PodRsCodeTypes.WrongInputParameters).ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("به علت بروز مشکل عملیات شما انجام نشد", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateInvalidPodResponse_ThrowException()
        {
            try
            {
                var inputRequest = BaseRequestModelBuilder.BuildValidModel().ToJson();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", RandomGenerator.StringMaker.Get());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(((int)PodRsCodeTypes.WrongInputParameters).ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("به علت بروز مشکل عملیات شما انجام نشد", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        [Theory]
        [MemberData(nameof(PersonCode.InvalidModel), MemberType = typeof(PersonCode))]
        public async Task MediateInFlow_GeneratePodSuccessPersonCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", PodResponseModelBuilder.BuildValidModel().ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(inputTest.RsCode.First().ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal(".شناسه فرد معتبر نمیباشد", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        [Theory]
        [MemberData(nameof(PersonType.InvalidModel), MemberType = typeof(PersonType))]
        public async Task MediateInFlow_GeneratePodSuccessPersonType_ThrowsException(InputTest inputTest)
        {
            try
            {
                var podSuccess = PodResponseModelBuilder.BuildValidModel();
                podSuccess.ResultData.Result.DepositType = (int)PersonTypes.LegalPerson;
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", podSuccess.ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(inputTest.RsCode.First().ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("شناسه فرد با نوع حساب یکسان نمی باشد", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        [Theory]
        [MemberData(nameof(CurrencyCode.InvalidModel), MemberType = typeof(CurrencyCode))]
        public async Task MediateInFlow_GeneratePodSuccessCurrency_ThrowsException(InputTest inputTest)
        {
            try
            {
                var inputRequest = BaseRequestModelBuilder.BuildValidModel();
                inputRequest.PersonType = inputTest.RequestBody.GetJsonStrPropValue("ResultData.Result.DepositType");
                inputRequest.PersonCode = GetPersonCode(inputRequest.PersonType.ToSafeInt());
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(inputTest.RsCode.First().ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("حساب ارزی است.", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        [Theory]
        [MemberData(nameof(AccountState.InvalidModel), MemberType = typeof(AccountState))]
        public async Task MediateInFlow_GeneratePodSuccessNotPersonAccountStateNotClosedBy21Rule_ThrowsException(InputTest inputTest)
        {
            try
            {
                var inputRequest = BaseRequestModelBuilder.BuildValidModel();
                inputRequest.PersonType = inputTest.RequestBody.GetJsonStrPropValue("ResultData.Result.DepositType");
                inputRequest.PersonCode = GetPersonCode(inputRequest.PersonType.ToSafeInt());
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(inputTest.RsCode.First().ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("شماره حساب با صاحب حساب تطابق ندارد", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        [Theory]
        [MemberData(nameof(HasPerson.InvalidModel), MemberType = typeof(HasPerson))]
        public async Task MediateInFlow_GeneratePodSuccessIsNotPerson_ThrowsException(InputTest inputTest)
        {
            try
            {
                var inputRequest = BaseRequestModelBuilder.BuildValidModel();
                inputRequest.PersonType = inputTest.RequestBody.GetJsonStrPropValue("ResultData.Result.DepositType");
                inputRequest.PersonCode = GetPersonCode(inputRequest.PersonType.ToSafeInt());
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(inputTest.RsCode.First().ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("شماره حساب با صاحب حساب تطابق ندارد", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }
        [Theory]
        [MemberData(nameof(InActive.InvalidModel), MemberType = typeof(InActive))]
        public async Task MediateInFlow_GeneratePodSuccessIsPersonTrueInActive_ThrowsException(InputTest inputTest)
        {
            try
            {
                var inputRequest = BaseRequestModelBuilder.BuildValidModel();
                var podResponse = inputTest.RequestBody.JsonDeserialize<InquiryPodDepositResponseTest>();
                inputRequest.PersonType = "2";
                inputRequest.PersonCode = GetPersonCode(2);
                podResponse.ResultData.Result.Owners[0].PersonType = 2;
                podResponse.ResultData.Result.Owners[0].PersonCode = inputRequest.PersonCode;
                podResponse.ResultData.Result.DepositType = 2;
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
                DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", podResponse.ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actualEndPoint = DispatcherMessage.EndPointResponse;
                Assert.Equal(inputTest.RsCode.First().ToString(), actualEndPoint.GetJsonStrPropValue("ErrorCode"));
                Assert.Equal("شناسه فرد اعلام شده غیرفعال می باشد.", actualEndPoint.GetJsonStrPropValue("ErrorMessage"));
            }
        }

        #region SUCCESS
        [Fact]
        public async Task MediateInFlow_GeneratePodSuccessNotReal_SuccessResult()
        {
            var podResponse = PodResponseModelBuilder.BuildActiveValidModel(2);
            var inputRequest = BaseRequestModelBuilder.BuildValidModel();

            inputRequest.IsReal = false;
            inputRequest.PersonType = "2";
            inputRequest.PersonCode = podResponse.ResultData.Result.PersonCode;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
            DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", podResponse.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(ResultConsts.JsonContentType, DispatcherMessage.ContentType);
            var result = DispatcherMessage.GetExtraValue<string>($"{ResultConsts.Request}-{ResultConsts.CalculateResultMediator}");
            Assert.NotEmpty(result);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
        }
        [Fact]
        public async Task MediateInFlow_GeneratePodSuccess_SuccessResult()
        {
            var podResponse = PodResponseModelBuilder.BuildActiveValidModel(1);
            var endpoint = podResponse.ToJson();
            var inputRequest = BaseRequestModelBuilder.BuildValidModel();
            inputRequest.PersonCode = podResponse.ResultData.Result.PersonCode;
            inputRequest.PersonType = ((int)PersonTypes.RealPerson).ToString();
            inputRequest.IsReal = true;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
            DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", endpoint);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            ManageSuccessAssertion(endpoint);
        }
        [Fact]
        public async Task MediateInFlow_GeneratePodSuccessClosedBy21Rule_SuccessResult()
        {
            var podResponse = PodResponseModelBuilder.BuildActiveValidModel(2);
            podResponse.ResultData.Result.AccountState = "9";

            var inputRequest = BaseRequestModelBuilder.BuildValidModel();
            inputRequest.PersonCode = podResponse.ResultData.Result.PersonCode;
            inputRequest.PersonType = GetPersonType(podResponse.ResultData.Result.PersonCode);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToJson());
            ChangePodOwnerPersonType(podResponse, 3);
            var endpoint = podResponse.ToJson();
            DispatcherMessage.SetExtraValue($"{ResultConsts.Response}-{ResultConsts.DigitalMediatorName}", endpoint);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            ManageSuccessAssertion(endpoint);
        }
        #endregion

        #region PRIVATE METHODS
        private void ManageSuccessAssertion(string endpoint)
        {
            var result = DispatcherMessage.GetExtraValue<string>($"{ResultConsts.Request}-{ResultConsts.CalculateResultMediator}");
            Assert.NotEmpty(result);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(ResultConsts.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(endpoint.GetJsonStrPropValue("ResultData.Result.Amount"), result.GetJsonStrPropValue("TotalBalance"));
            Assert.Equal(endpoint.GetJsonStrPropValue("ResultData.Result.WithdrawableAmount"), result.GetJsonStrPropValue("AvailableBalance"));
            Assert.Equal(endpoint.GetJsonStrPropValue("ResultData.Result.AccountState"), result.GetJsonStrPropValue("AccountStatus"));
            Assert.NotEmpty(result.GetJsonStrPropValue("Persons"));
            var firstActualPerson = result.GetJsonStrPropValue("Persons[0]");
            var firstExpectedPerson = endpoint.GetJsonStrPropValue("ResultData.Result.Owners[0]");
            Assert.Equal(firstExpectedPerson.GetJsonStrPropValue("PersonType"), firstActualPerson.GetJsonStrPropValue("PersonType"));
            Assert.Equal(firstExpectedPerson.GetJsonStrPropValue("PersonCode"), firstActualPerson.GetJsonStrPropValue("PersonCode"));
            Assert.Equal(firstExpectedPerson.GetJsonStrPropValue("FirstName"), firstActualPerson.GetJsonStrPropValue("FirstName"));
            Assert.Equal(firstExpectedPerson.GetJsonStrPropValue("LastName"), firstActualPerson.GetJsonStrPropValue("LastName"));
            Assert.Equal(firstExpectedPerson.GetJsonStrPropValue("OwnerPercent"), firstActualPerson.GetJsonStrPropValue("OwnerPercent"));
        }

        private void ChangePodOwnerPersonType(Models.Pod.InquiryPodDepositResponseTest podResponse, int personType)
        {
            var owners = podResponse.ResultData.Result.Owners;
            for (int i = 0; i < owners.Count; i++)
            {
                owners[i].PersonType = personType;
                owners[i].PersonCode = GetPersonCode(personType);
            }
        }

        private string GetPersonType(string personCode)
        {
            var personType = string.Empty;
            if (personCode.Length == 10)
                personType = "1";
            if (personCode.Length == 11)
                personType = "2";
            if (personCode.Length == 13)
                personType = "3";
            return personType;
        }
        private string GetPersonCode(int personType)
        {
            var personCode = string.Empty;
            if (personType == 1)
                personCode = RandomGenerator.StringMaker.GetNumeric(10);

            if (personType == 2)
                personCode = RandomGenerator.StringMaker.GetNumeric(11);
            if (personType == 3 || personType == 4)
                personCode = RandomGenerator.StringMaker.GetNumeric(13);
            return personCode;
        }
        #endregion
    }
}
