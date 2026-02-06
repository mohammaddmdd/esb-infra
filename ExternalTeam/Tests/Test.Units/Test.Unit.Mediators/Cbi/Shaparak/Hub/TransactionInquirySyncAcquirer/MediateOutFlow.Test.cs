using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Newtonsoft.Json;
using Test.Unit.Shared.Helpers;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models.SubModels;
using Mediator.Shaparak.TransactionInquirySyncAcquirer.Models;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Shaparak.TransactionInquirySyncAcquirer.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_HubShaparakSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.SuccessModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResult = ResultTest.Set(successMessage, BaseResponseModelBuilder.SuccessModel);

            var result = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_HubShaparakFailedModel_FailedResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.FailedModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            List<ErrorItemWithValue> errors = await GenerateErrors(RequestManager, BaseResponseModelBuilder.FailedModel.Errors);
            var message = await RequestManager.GetResultMessageByRsCode(4258);

            var expectedResult = ResultTest.Set(message, null, errors);

            var result = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_HubShaparakTransactionNotFoundModel_FailedResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.TransactionNotFoundModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(1108);

            var expectedResult = ResultTest.Set(message, null, null);

            var result = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_HubShaparakInProgressModel_FailedResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.InProgressModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode(2593);

            var expectedResult = ResultTest.Set(message, null, null);

            var result = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(result);
        }

        #region PrivateMethods       

        private async Task<List<ErrorItemWithValue>> GenerateErrors(IRequestManager requestManager, List<ResponseErrorTest> errors)
        {
            if (errors == null || !errors.Any())
                return null;

            var errorList = new List<ErrorItemWithValue>();
            var properties = ExtractInputProperties();

            foreach (var error in errors)
            {
                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("HubShaparak", error.ErrorCode);

                if (message.RsCode == 4129 && !string.IsNullOrEmpty(error.ErrorDescription))
                    message.FaMessage = error.ErrorDescription;

                if (!string.IsNullOrWhiteSpace(error.ReferenceName))
                {
                    var refName = error.ReferenceName.Split(":").ToList();

                    foreach (var item in refName)
                    {
                        var param = properties.FirstOrDefault(p => p.Key.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? item;

                        errorList.Add(new ErrorItemWithValue
                        {
                            Code = message.RsCode,
                            Desc = message.FaMessage,
                            ParamName = param,
                            ParamPath = param,
                            Values = new List<object> { error.OriginalValue }
                        });
                    }
                }
                else if (errors.Count == 1)
                    return null;
                else
                {
                    errorList.Add(new ErrorItemWithValue
                    {
                        Code = message.RsCode,
                        Desc = message.FaMessage,
                        Values = new List<object> { error.OriginalValue }
                    });
                }
            }

            return errorList;
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trackingNumber" , nameof(InputRequest.TransactionId) },
                        { "transactionId" , nameof(InputRequest.ShaparakTID) },
                        { "registrationDate" , nameof(InputRequest.RegistrationDate) }
                     };
        }

        #endregion
    }
}
