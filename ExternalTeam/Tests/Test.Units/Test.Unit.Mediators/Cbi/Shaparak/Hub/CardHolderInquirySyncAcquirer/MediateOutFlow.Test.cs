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
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Shared;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Helpers;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Shaparak.CardHolderInquirySyncAcquirer.Mediator>
    {
        public MediateOutFlowTest()
        {
            AddTransaction(DispatcherMessage,Logger);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_HubShaparakSuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResult = ResultTest.Set(successMessage, BaseResponseModelBuilder.ValidModel);

            var result = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_HubShaparakFailedTransactionNotFoundErrorModel_FailedResult()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.FailureModelTransactionNotFound.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetResultMessageByRsCode((int)RsCodeType.TransactionNotFound);

            var expectedResult = ResultTest.Set(message, BaseResponseModelBuilder.FailureModelTransactionNotFound);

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
            Assert.Equal(HubConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal((int)RsCodeType.FailedResponseFromServiceProvider, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
        }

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
                Assert.Equal(HubConst.JsonContentType, DispatcherMessage.ContentType);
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
                Assert.Equal(HubConst.JsonContentType, DispatcherMessage.ContentType);
            }
        }

        #region Private Methods

        internal static async void AddTransaction(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var privateKey = CommonTest.GetPrivateKey(HubConst.ESBPrivateKey, logger);
            if (string.IsNullOrEmpty(privateKey))
                throw new MediatorException("PrivateKey Not Valid", (int)RsCodeType.WrongInputParameters);           

            var getTran = await dispatcherMessage.GetTransactionId(RandomGenerator.StringMaker.Get(10));
            if (!getTran.IsSuccess)
                throw new MediatorException("Check Input TrxId Or BTM", getTran.RsCode);

            var destinationPAN = RandomGenerator.StringMaker.Get(16);
            var transactionObj = new TransferCardTransaction
            {
                TransactionId = getTran.TransactionId,
                MerchantId = RandomGenerator.StringMaker.GetNumeric(15),
                Amount = RandomGenerator.LongMaker.Get(0, 90000000),
                EncryptDestinationPAN = CommonTest.EncryptData(destinationPAN, privateKey, logger),
                HashDestinationPAN = CommonTest.HashSha256(destinationPAN, logger),
                MaskDestinationPAN = CommonTest.MaskData(destinationPAN),
                TermId = RandomGenerator.StringMaker.GetNumeric(8),
                TerminalType = Shared.ReqTerminalType.Mobile.ToSafeString(),
                ClientIp = "192.168.10.100",
                SpecialNumber = RandomGenerator.StringMaker.GetNumeric(5),
                IsShaparak = true,
                RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime,
                CardId = RandomGenerator.StringMaker.Get(16)
            };

            var transaction = new Transaction<TransferCardTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.CardInformation);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private async Task<(Message, List<ErrorItemWithValue>)> GenerateErrors(IRequestManager requestManager, ResponseTest response)
        {
            var mainMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
            if (response == null || response.Errors == null || !response.Errors.Any())
                return (mainMessage, null);

            var errorList = new List<ErrorItemWithValue>();
            foreach (var error in response?.Errors)
            {
                error.ErrorDescription = error.ErrorDescription?.Trim();
                var message = await requestManager.GetThirdPartyResultMessages(HubConst.SourceName, error.ErrorCode.ToSafeString());
                var errorItem = new ErrorItemWithValue
                {
                    Desc = error.ErrorDescription,
                    Code = message.RsCode,
                    ParamName = error.ReferenceName,
                    Values = new List<object> { error.OriginalValue }
                };

                errorList.Add(errorItem);
            }

            return (mainMessage, errorList);
        }

        #endregion
    }
}
