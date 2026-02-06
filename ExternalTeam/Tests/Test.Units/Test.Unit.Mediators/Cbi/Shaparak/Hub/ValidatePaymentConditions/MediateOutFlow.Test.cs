using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Shaparak.Hub.ValidatePaymentConditions.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_HubShaparakSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResult = ResultTest.Set(successMessage, BaseResponseModelBuilder.ValidModel);

            var result = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(result);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;            

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(ConstTest.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal((int)RsCodeType.InvalidServerResponse, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
        }

        [Fact]
        public async Task MediateOutFlow_InvalidResponse_ThrowException()
        {
            try
            {
                var response = $@"{RandomGenerator.StringMaker.Get()}"; ;
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(ConstTest.JsonContentType, DispatcherMessage.ContentType);
            }
        }

        [Fact]
        public async Task MediateOutFlow_ServiceBadRequest_ThrowException()
        {
            try
            {
                var strResponse = @"";
                if (string.IsNullOrEmpty(strResponse))
                    DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
                else
                    DispatcherMessage.EndPointResponse = strResponse;

                DispatcherMessage.IsSuccessStatusCode = false;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.InvalidServerResponse.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(ConstTest.JsonContentType, DispatcherMessage.ContentType);
            }
        }        

        #region PrivateMethods       

        private async Task<List<ErrorItemWithValueTest>> GenerateErrors(DispatcherMessage dispatcherMessage, IRequestManager requestManager, List<ResponseErrorTest> errors)
        {
            if (errors == null || !errors.Any())
                return null;

            var errorList = new List<ErrorItemWithValueTest>();
            var properties = ExtractInputProperties();
            foreach (var error in errors)
            {
                var mappedError = await requestManager.GetThirdPartyResultMessages(ConstTest.SourceName, error.ErrorCode.ToString());
                var param = !string.IsNullOrWhiteSpace(error.ReferenceName)
                    ? properties.FirstOrDefault(p => p.Key.IndexOf(error.ReferenceName, StringComparison.OrdinalIgnoreCase) >= 0).Value
                    : null;
                var errorItem = new ErrorItemWithValueTest
                {
                    Code = mappedError.RsCode,
                    Desc = mappedError.FaMessage,
                    ParamName = param,
                    ParamPath = param,
                    Values = param == null ? null : new List<object> { error.OriginalValue }
                };
                errorList.Add(errorItem);
            }
            return errorList;
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "accessAddress" , nameof(InputRequest.AccessAddress) },
                        { "actionType" , nameof(InputRequest.ActionType) },
                        { "agentNationalId" , nameof(InputRequest.AgentNationalId) },
                        { "agentPersonType" , nameof(InputRequest.AgentPersonType) },
                        { "amount" , nameof(InputRequest.Amount) },
                        { "trackingNumber" , nameof(InputRequest.TrackingNumber) },
                        { "iban" , nameof(InputRequest.Iban) },
                        { "localization" , nameof(InputRequest.Localization) },
                        { "mainNationalId" , nameof(InputRequest.MainNationalId) },
                        { "mainPersonType" , nameof(InputRequest.MainPersonType) },
                        { "paymentInstrumentId" , nameof(InputRequest.PaymentInstrumentId) },
                        { "paymentInstrumentType" , nameof(InputRequest.PaymentInstrumentType) },
                        { "signers" , nameof(InputRequest.Signers) },
                        { "cellphoneNumber" , nameof(InputRequest.CellphoneNumber) },
                     };
        }

        #endregion
    }
}
