using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.TransferConfirmationSyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Shared;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Shaparak.TransferConfirmationSyncAcquirer.Mediator>
    {       
        //[Theory]
        //[MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        //public async Task MediateOutFlow_HubShaparakSuccessResponseModel_SuccessResult(InputTest inputTest)
        //{
        //    var inputResponse = @"";
        //    if (string.IsNullOrEmpty(inputResponse))
        //        inputResponse = inputTest.RequestBody;
        //    DispatcherMessage.EndPointResponse = inputResponse;

        //    DispatcherMessage.SetExtraValue(ShaparakConst.AutoVerify,true);

        //    await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

        //    var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
        //    var successMessage = await RequestManager.GetResultMessageByRsCode(1);
        //    var expectedResult = ResultTest.Set(successMessage, BaseResponseModelBuilder.ValidModel);

        //    var result = ObjectComparer.Compare(actual, expectedResult);

        //    Assert.Empty(result);
        //}
                

        [Fact]
        public async Task MediateOutFlow_InvalidResponse_ThrowException()
        {
            try
            {
                var response = $@"{RandomGenerator.StringMaker.Get()}";
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(ShaparakConst.JsonContentType, DispatcherMessage.ContentType);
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
                Assert.Equal(ShaparakConst.JsonContentType, DispatcherMessage.ContentType);
            }
        }

        #region Private Methods        

        private async Task<(Message, List<ErrorItemWithValue>)> GenerateErrors(IRequestManager requestManager, Response response)
        {
            var mainMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);
            if (response == null || response.Errors == null || !response.Errors.Any())
                return (mainMessage, null);

            var errorList = new List<ErrorItemWithValue>();
            var properties = ExtractInputProperties();

            foreach (var error in response?.Errors)
            {
                var mappedError = await requestManager.GetThirdPartyResultMessages(ShaparakConst.SourceName, error.ErrorCode.ToSafeString());
                var param = !string.IsNullOrWhiteSpace(error.ReferenceName)
                    ? properties.FirstOrDefault(p => p.Key.IndexOf(error.ReferenceName, StringComparison.OrdinalIgnoreCase) >= 0).Value
                    : error.ReferenceName;
                var errorItem = new ErrorItemWithValue
                {
                    Code = mappedError.RsCode,
                    Desc = mappedError.FaMessage,
                    ParamName = param,
                    ParamPath = param,
                    Values = new List<object> { error.OriginalValue }
                };

                errorList.Add(errorItem);
            }
            return (mainMessage, errorList);
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "transactionId" , nameof(InputRequest.TransactionId) },
                        { "cardId" , nameof(InputRequest.ShaparakTID) },
                        { "destinationPAN" , nameof(InputRequest.RegistrationDate) },
                        { "amount" , nameof(InputRequest.Amount) },
                        { "specialNumber" , nameof(InputRequest.RegisterDate) },
                     };
        }

        #endregion
    }
}
