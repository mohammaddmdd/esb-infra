//using Xunit;
//using System;
//using System.Linq;
//using Newtonsoft.Json;
//using System.Threading.Tasks;
//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Helpers;
//using System.Collections.Generic;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using Mediator.Shaparak.Hub.CardTransferSyncAcquirer.Models;
//using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Models;
//using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Models.SubModels;
//using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Builders.ResponseModels;

//namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer
//{
//    public class MediateOutFlowTest : MediatorInitializer<Mediator.Shaparak.Hub.CardTransferSyncAcquirer.Mediator>
//    {
//        [Fact]
//        public async Task MediateOutFlow_HubShaparakSuccessResponseModel_SuccessResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.SuccessResponse.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
//            var expectedResult = ResultTest.Set(successMessage, ResponseModelBuilder.SuccessResponse);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedTrackingNumberErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedTrackingNumberError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedTrackingNumberError.Errors);

//            var expectedResult = ResultTest.Set(message,  null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedServerErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedServerError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedServerError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedTrackingNumberAndServerErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedTrackingNumberAndServerError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedTrackingNumberAndServerError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedTrackingNumberAndCellphoneErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedTrackingNumberAndCellphoneError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedTrackingNumberAndCellphoneError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedServerAndAccessErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedServerAndAccessError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedServerAndAccessError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedConflictErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedConflictError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedConflictError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedTrackingNumberAndConflictErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedTrackingNumberAndConflictError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedTrackingNumberAndConflictError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedServerAndConflictErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedServerAndConflictError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedServerAndConflictError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        [Fact]
//        public async Task MediateOutFlow_HubShaparakFailedServerAndTrackingNumberAndConflictErrorModel_FailedResult()
//        {
//            var strResponse = @"";
//            if (string.IsNullOrEmpty(strResponse))
//                DispatcherMessage.EndPointResponse = ResponseModelBuilder.FailedServerAndTrackingNumberAndConflictError.ToJson();
//            else
//                DispatcherMessage.EndPointResponse = strResponse;

//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
//            (Message message, List<ErrorItemWithValueTest> errors) = await GenerateErrors(ResponseModelBuilder.FailedServerAndTrackingNumberAndConflictError.Errors);

//            var expectedResult = ResultTest.Set(message, null, errors);

//            var result = ObjectComparer.Compare(actual, expectedResult);

//            Assert.Empty(result);
//        }

//        #region PrivateMethods       

//        private async Task<(Message rootMessage, List<ErrorItemWithValueTest> errors)> GenerateErrors(List<ResponseErrorTest> errors)
//        {
//            var rootMessage = await RequestManager.GetResultMessageByRsCode(4129);

//            if (errors == null || !errors.Any())
//                return (rootMessage, null);

//            var errorList = new List<ErrorItemWithValueTest>();
//            var properties = ExtractInputProperties();

//            foreach (var error in errors)
//            {
//                var message = await RequestManager.GetThirdPartyResultMessages("HubShaparakRemote", error.ErrorCode.GetValueOrDefault(0).ToSafeString());
//                if (message.RsCode == 0)
//                {
//                    message.RsCode = 4129;
//                    if (!string.IsNullOrEmpty(error.ErrorDescription))
//                        message.FaMessage = error.ErrorDescription;
//                    else
//                        message.FaMessage = (await RequestManager.GetResultMessageByRsCode(4129)).FaMessage;
//                }

//                if (!string.IsNullOrWhiteSpace(error.ReferenceName))
//                {
//                    var refName = error.ReferenceName.Split(":").ToList();

//                    foreach (var item in refName)
//                    {
//                        var param = properties.FirstOrDefault(p => p.Key.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? item;

//                        errorList.Add(new ErrorItemWithValueTest
//                        {
//                            Code = message.RsCode,
//                            Desc = message.FaMessage,
//                            ParamName = param,
//                            ParamPath = param,
//                            Values = new List<object> { error.OriginalValue }
//                        });
//                    }
//                }
//                else if (errors.Count == 1)
//                    return (message, null);
//                else
//                {
//                    errorList.Add(new ErrorItemWithValueTest
//                    {
//                        Code = message.RsCode,
//                        Desc = message.FaMessage,
//                        Values = new List<object> { error.OriginalValue }
//                    });
//                }
//            }

//            rootMessage = await RequestManager.GetResultMessageByRsCode(4129);
//            return (rootMessage, errorList);
//        }

//        private Dictionary<string, string> ExtractInputProperties()
//        {
//            return new Dictionary<string, string>
//                     {
//                        { "trackingNumber" , nameof(InputRequestTest.TrackingNumber) },
//                        { "actionType" , nameof(InputRequestTest.ActionType) },
//                        { "mainPersonType" , nameof(InputRequestTest.MainPersonType) },
//                        { "mainNationalId" , nameof(InputRequestTest.MainNationalId) },
//                        { "agentPersonType" , nameof(InputRequestTest.AgentPersonType) },
//                        { "agentNationalId" , nameof(InputRequestTest.AgentNationalId) },
//                        { "iban" , nameof(InputRequestTest.Iban) },
//                        { "amount" , nameof(InputRequestTest.Amount) },
//                        { "localization" , nameof(InputRequestTest.Localization) },
//                        { "cellphoneNumber" , nameof(InputRequestTest.CellphoneNumber) },
//                        { "accessAddress" , nameof(InputRequestTest.AccessAddress) }
//                     };
//        }

//        #endregion
//    }
//}
