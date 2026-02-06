using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Sayah.GetFollowCD.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Shared;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.ResponseModelBuilder;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models.SubModels;
using Mediator.Sayah.GetFollowCD.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Sayah.GetFollowCD.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_Unsuccess()
        {
            var hasTransaction = true;
            var res = BaseResponseModelBuilder.BuildUnsuccessModel();
            try
            {
                var strResponse = @"";

                if (string.IsNullOrEmpty(strResponse))
                    DispatcherMessage.EndPointResponse = res;
                else
                    DispatcherMessage.EndPointResponse = strResponse;

                if (hasTransaction)
                    GenerateTransaction();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception)
            {
                var expectedResponse = await res.XmlDeserialize<FailedResponseTest>();
                var getFollowCDResult = expectedResponse.Body.GetFollowCDResponse.GetFollowCDResult;
                var errors = await GetErrors(getFollowCDResult);
                var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
                var message = await RequestManager.GetResultMessageByRsCode(0);
                var expectedResult = ResultTest.SetFailed(message, errors);
                var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
                Assert.Empty(compareResult);
                if (hasTransaction)
                {
                    var transaction = DispatcherMessage.Transactions.Last();
                    var transactionObject = (GetFollowCdTransaction)transaction.TransactionObject;
                    Assert.NotNull(transaction);
                    Assert.Equal(message.RsCode, transaction.RsCode);
                    var errorList = getFollowCDResult.Errors.Error.Select(error => error.ErrorCd).ToList();
                    var rsCodes = string.Join(",", errorList);
                    Assert.Equal(rsCodes, transactionObject.ErrorCode);
                    Assert.False(transactionObject.IsSuccess);
                    Assert.Equal(message.FaMessage, transactionObject.Message);
                    Assert.Equal(string.Empty, transactionObject.FollowCodeResponse);
                }
            }
        }

        [Fact]
        public async Task MediateOutFlow_ValidResponseModel_Success()
        {
            var hasTransaction = true;
            var res = BaseResponseModelBuilder.BuildSuccessModel();

            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = res;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            if (hasTransaction)
                GenerateTransaction();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedResponse = await res.XmlDeserialize<SuccessResponseTest>();
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResult = ResultTest.SetSuccess(message, expectedResponse.Body.GetFollowCDResponse.GetFollowCDResult);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
            if (hasTransaction)
            {
                var transaction = DispatcherMessage.Transactions.Last();
                var transactionObject = (GetFollowCdTransaction)transaction.TransactionObject;
                Assert.NotNull(transaction);
                Assert.Equal(message.RsCode, transaction.RsCode);
                Assert.Equal("1", transactionObject.ErrorCode);
                Assert.True(transactionObject.IsSuccess);
                Assert.Equal(message.FaMessage, transactionObject.Message);
                Assert.Equal(expectedResponse.Body.GetFollowCDResponse.GetFollowCDResult.ReturnValue.ToString(), transactionObject.FollowCodeResponse);

            }
        }

        private void GenerateTransaction()
        {
            DispatcherMessage.SetExtraValue("FollowCdTransactionId", GetFollowCdTestConst.TransactionId);
            DispatcherMessage.Transactions.Add(new Transaction
            {
                TransactionObject = new GetFollowCdTransaction
                {
                    AccountNature = RandomGenerator.StringMaker.Get(),
                    AccountState = RandomGenerator.StringMaker.Get(),
                    AccountType = RandomGenerator.StringMaker.Get(),
                    BankCode = RandomGenerator.StringMaker.Get(),
                    DataKind = RandomGenerator.IntegerMaker.Get(10, 20),
                    DepositType = RandomGenerator.StringMaker.Get(),
                    FollowCodeRequest = RandomGenerator.StringMaker.Get(),
                },
                TransactionId = GetFollowCdTestConst.TransactionId
            });
        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            try
            {
                var response = @"";
                if (string.IsNullOrWhiteSpace(response))
                {
                    response = RandomGenerator.StringMaker.Get();
                }
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                Assert.NotEmpty(DispatcherMessage.EndPointResponse);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.Equal(0, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }
        }

        #region PrivateMethods
        private List<string> ExtractInputProperties()
        {
            return new List<string>
                   {
                       "Customer.CustomerType",
                       "Customer.LegalId",
                       "Customer.NationalCd",
                       "Customer.Sex",
                       "Customer.ShahabCd",
                       "Customer.SpecialCases",
                       "Account.AccountCode",
                       "Account.AccountNature",
                       "Account.AccountState",
                       "Account.AccountType",
                       "Account.ArzCode",
                       "Account.BankCode",
                       "Account.ChangeDate",
                       "Account.DepositType",
                       "Account.FollowCode",
                       "Account.OpenDate",
                       "Account.SamatId",
                       "Account.ShebaId",
                       "Account.ShobeCode",
                       "Account.WithdrawalDeviceType"
                   };
        }
        private async Task<List<ErrorItem>> GetErrors(FailedGetFollowCDResultTest result)
        {
            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in result.Errors.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                var message = await RequestManager.GetThirdPartyResultMessages("Sayah", error.ErrorCd.ToString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);

                if (propPath != null)
                {
                    errorResponseList.Add(new ErrorItem
                    {
                        Desc = message.FaMessage,
                        Code = message.RsCode,
                        ParamName = error.ErrorDsc,
                        ParamPath = propPath
                    });
                }
                else
                {
                    errorResponseList.Add(new ErrorItem
                    {
                        Desc = error.ErrorDsc,
                        Code = message.RsCode,
                    });
                }

            }
            return errorResponseList;
        }
        #endregion

    }
}
