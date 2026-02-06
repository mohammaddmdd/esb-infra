using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using System.Text;
using Mediaor.OpenDepositwithInterest;
using ServiceBus.ApiGateway.Core.Business.Models;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.OpenDepositwithInterest.Helpers;

namespace Mediator.OpenDepositwithInterest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestModel = requestContent.JsonDeserialize<RequestObject>();

                //var getTran = await dispatcherMessage.GetTransactionId();
                //if (!getTran.IsSuccess && getTran.Message.RsCode != 1056)
                //    throw new MediatorException(getTran.Message.FaMessage, getTran.Message.RsCode);

                // dispatcherMessage.SetExtraValue("TransactionId", requestModel.TransactionId);
                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                await Validator.CheckTransactionId(dispatcherMessage, requestManager, requestModel);

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                $@"<list>
                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{(string.IsNullOrEmpty(requestModel.CurrentBranchCode) ? currentBranch : requestModel.CurrentBranchCode)}"">
                    <usecase pattern=""open-simple-special-deposi-with-interest.txt"" subsystem=""deposit"" name=""open-simple-special-deposit-with-interest"">
                        <request no=""1""/>
                        <request no=""2"">
                        <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                        <parameter key=""depositType"" value=""{requestModel.DeposType}"" type=""constant""/>
                        <parameter key=""currency"" value=""select isoCode from SwiftInfo where swiftCode='{requestModel.Currency}'"" type=""query""/>
                        <parameter key=""sourceDeposit"" value=""{requestModel.SourceDeposit}"" type=""constant""/>
                        <parameter key=""destDeposit"" value=""{requestModel.DestDeposit}"" type=""constant""/>
                        <parameter key=""amount"" value=""{requestModel.Amount}"" type=""constant""/>
                        <parameter key=""transactionId"" value=""{requestModel.TransactionId}"" type=""constant""/> 
                        <parameter key=""signValidationEndDate"" value=""{requestModel.SignValidationEndDate}"" type=""constant""/>
                        <parameter key=""relationValidationStartDate"" value=""{requestModel.RelationValidationStartDate}"" type=""constant""/>
                        <parameter key=""signValidationStartDate"" value=""{requestModel.SignValidationStartDate}"" type=""constant""/>
                        <parameter key=""relationValidationEndDate"" value=""{requestModel.RelationValidationEndDate}"" type=""constant""/>
                        <parameter key=""destinationEntity"" value=""{requestModel.DestinationEntity}"" type=""constant""/>
                        <parameter key=""destinationTitle"" value=""{requestModel.DestinationTitle}"" type=""constant""/>
                        <parameter key=""destinationTypeCode"" value=""{requestModel.DestinationTypeCode}"" type=""constant""/>
                        <parameter key=""causeTypeCode"" value=""{requestModel.CauseTypeCode}"" type=""constant""/>
                        <parameter key=""openerBranch"" value=""{requestModel.OpenerBranch}"" type=""constant""/>
                        </request>
                    </usecase>
                </usecases>
                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {            
            string result;
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1060);
                result = SetUnsuccessResult(message, false);
            }
            else
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;

                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<Response>());

                if (serializedResult is Response castModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.TransferMoneyReturnVO.RsCode);
                    if (message.RsCode == 1)
                        result = SetSuccessResult(message, castModel.TransferMoneyReturnVO);
                    else
                    {
                        bool isSuccess = castModel.TransferMoneyReturnVO.RsCode.ToLower() == "ge_98";
                        message.FaMessage = castModel.TransferMoneyReturnVO.ErrorMessage;
                        result = SetUnsuccessResult(message, isSuccess);
                    }
                }
                else
                {
                    var generalModel = (serializedResult as GeneralVO);
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    message.FaMessage = generalModel.errorMessage;
                    result = SetUnsuccessResult(message, false);
                }
            }

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetUnsuccessResult(Message message, bool isSuccess)
        {
            return new
            {
                IsSuccess = isSuccess,
                message.RsCode,
                Message = message.FaMessage,
                transactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss")
            }.ToJson();
        }

        private string SetSuccessResult(Message message, TransferMoneyReturnVO data)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                TransactionDate = data.ResponseDateTime.Replace("-", " ").Substring(0, 19),
                data.DepositNumber,
                data.CurrentAmount,
                data.CurrentWithdrawableAmount,
                data.Iban,
            }.ToJson();
        }
    }
}
