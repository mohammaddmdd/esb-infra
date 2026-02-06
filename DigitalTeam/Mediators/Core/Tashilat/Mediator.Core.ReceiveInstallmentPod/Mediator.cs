using Mediator.Core.ReceiveInstallmentPod.Models;
using ReceivePodInstallmentTransaction = Mediator.Core.ReceiveInstallmentPod.Models.TransactionModels.ReceivePodInstallmentTransaction;
using Mediator.Core.ReceiveInstallmentPod.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Core.ReceiveInstallmentPod
{
    /// <summary>
    /// سرویس پرداخت قسط تسهیلات (پاد)
    /// ESBDGT-575, ESBDGT-986
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (IsBadRequest(requestModel, out string paramName))
                {
                    throw new MediatorException("Invalid input", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeTypes.WrongInputParameters, Desc = "", ParamName = paramName } });
                }

                var username = dispatcherMessage.ApiOptions[Settings.Username];
                var password = dispatcherMessage.ApiOptions[Settings.Password];
                var ip = dispatcherMessage.ApiOptions[Settings.IP];
                var currentBranch = dispatcherMessage.ApiOptions[Settings.CurrentBranch];

                //currentBranch = "1";

                var getTran = await dispatcherMessage.GetTransactionIdVer02(requestModel.TransactionId);
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                string assuranceSerial = requestModel?.AssuranceSerial != null && requestModel.AssuranceSerial.Any() ? string.Join("#", requestModel.AssuranceSerial.Where(y => !string.IsNullOrEmpty(y))) : "";
                string deltaUsedCost = requestModel?.DeltaUsedCost != null && requestModel.DeltaUsedCost.Any() ? string.Join("#", requestModel.DeltaUsedCost) : "";

                string accessToken = string.Empty;
                if (dispatcherMessage.RequestHeaders.ContainsKey(ConstVariables.AccessToken))
                {
                    accessToken = dispatcherMessage.RequestHeaders[ConstVariables.AccessToken].First();
                    logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                }


                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                                $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list version=""2"">
                                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                            <usecase name=""receive-installment-pad"" transactionId=""{getTran.RequestTransactionId}"">
                                                <parameter key=""glEntity"" value=""{requestModel.GlEntity}""/>
                                                <parameter key=""type"" value=""{requestModel.Type}""/>
                                                <parameter key=""amount"" value=""{requestModel.Amount}""/>
                                                <parameter key=""fileNumber"" value=""{requestModel.FileNumber}""/>
                                                <parameter key=""assuranceSerial"" value=""{assuranceSerial}""/>
                                                <parameter key=""deltaUsedCost"" value=""{deltaUsedCost}""/>
                                                <parameter key=""effectiveDate"" value=""{requestModel.EffectiveDate}""/>
                                                <parameter key=""location"" value=""{requestModel.Location}""/>
                                                <parameter key=""interestGlEntity"" value=""{requestModel.InterestGlEntity}""/>
                                              </usecase>
                                        </usecases>
                                    </list>";

                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;


                var receivePodInstallmentTransaction = new ReceivePodInstallmentTransaction
                {
                    TransactionId = getTran.TransactionId,
                    Amount = requestModel.Amount,
                    SourceAccount = requestModel.GlEntity,
                    Type = requestModel.Type,
                    FileNumber = requestModel.FileNumber,
                    EffectiveDate = requestModel.EffectiveDate,
                    AssuranceSerials = requestModel.AssuranceSerial.ToJson(),
                    UsedCosts = requestModel.DeltaUsedCost.ToJson(),
                    Location = requestModel.Location,
                    MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                    {
                        AccessToken = accessToken
                    }.ToJson(),
                    InterestSourceAccount = requestModel.InterestGlEntity
                };
                dispatcherMessage.Transactions.Add(new Transaction<ReceivePodInstallmentTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, receivePodInstallmentTransaction, TransactionKind.ReceiveInstallmentPod));

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private bool IsBadRequest(InputRequest request, out string paramName)
        {
            if ((request.Type.ToUpper() != "DEPOSIT" && request.Type.ToUpper() != "ACCOUNT"))
            {
                paramName = "Type";
                return true;
            }
            if (request.TransactionId.Split('-')?.Length != 4)

            {
                paramName = "TransactionId";
                return true;
            }
            paramName = "";
            return false;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;//= new Message();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var transaction = dispatcherMessage.Transactions.Last();
                    var transactionObject = (ReceivePodInstallmentTransaction)transaction.TransactionObject;

                    string endpointResponse;
                    dynamic deserializedResult = null;

                    await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                    if (deserializedResult is List result)
                    {
                        var firstRecord = result.SearchLoanFileVO;
                        if (firstRecord != null)
                        {
                            if (firstRecord?.RsCode.ToLower() == "lo_01")
                            {
                                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, firstRecord?.RsCode);

                                endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result);
                                transactionObject.TransactionCode = result.SearchLoanFileVO.TransactionCode;

                            }
                            else
                            {

                                if ((firstRecord?.RsCode.Contains("_01")).GetValueOrDefault(false))
                                {
                                    message = await requestManager.GetResultMessageByRsCode(5261);
                                    endpointResponse = SetUnsuccessfulResult(message);
                                }
                                else
                                {

                                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, firstRecord?.RsCode);
                                    if (message.RsCode == (int)RsCodeTypes.SuccessResult)
                                    {
                                        endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result);
                                        transactionObject.TransactionCode = result.SearchLoanFileVO.TransactionCode;
                                    }
                                    else
                                    {
                                        var errorMsg = firstRecord?.ErrorMessage;
                                        message.FaMessage = string.IsNullOrEmpty(errorMsg) ? message.FaMessage : errorMsg;
                                        endpointResponse = SetUnsuccessfulResult(message);
                                    }
                                }
                            }

                            transactionObject.ErrorCode = firstRecord?.RsCode;
                            transactionObject.Message = message.FaMessage;
                        }
                        else
                        {
                            var unsuccessResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<UnsuccessResponse>();
                            message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, unsuccessResult?.AssuranceUsageVO?.RsCode);
                            if (!string.IsNullOrEmpty(unsuccessResult?.AssuranceUsageVO?.ErrorMessage))
                                message.FaMessage = unsuccessResult?.AssuranceUsageVO?.ErrorMessage;
                            endpointResponse = SetUnsuccessfulResult(message);
                            transactionObject.ErrorCode = unsuccessResult?.AssuranceUsageVO?.RsCode;
                            transactionObject.Message = message.FaMessage;
                        }
                    }
                    else
                    {
                        var generalModel = deserializedResult as GeneralVO;
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, generalModel.rsCode.ToSafeString());

                        if (generalModel.rsCode.ToLower() == CoreRsCodes.GE_98.ToLower())
                        {
                            var transactionCode = generalModel.transactionCode.ToSafeString();
                            endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, transactionCode);

                            message.RsCode = (int)RsCodeTypes.SuccessResult;
                            transactionObject.TransactionCode = transactionCode;
                        }
                        else
                        {
                            message.FaMessage = string.IsNullOrWhiteSpace(generalModel.errorMessage) ? message.FaMessage.ToSafeString() : generalModel.errorMessage.ToSafeString();
                            endpointResponse = SetUnsuccessfulResult(message);
                        }

                        transactionObject.ErrorCode = generalModel.rsCode;
                        transactionObject.Message = message.FaMessage;
                    }

                    dispatcherMessage.EndPointResponse = endpointResponse;
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                    transactionObject.IsSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult) || (message.RsCode == (int)RsCodeTypes.AlreadyDoneSuccessfuly);
                    transaction.RsCode = message.RsCode;
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                    dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(message);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private string SetSuccessfulResult(string message, int rsCode, List items)
        {
            var item = items.SearchLoanFileVO;
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = new
                {
                    item.Title,
                    item.Number,
                    item.InstallmentCount,
                    item.CurrencyName,
                    item.DebtAmount,
                    item.RemainingMainAmount,
                    item.CustomerName,
                    item.CustomerNumber,
                    item.FileState,
                    item.FileStatus,
                    item.CurrencySwiftCode,
                    item.TransactionCode,
                    InstallmentDetails = item?.InstallmentVOs.InstallmentVO.Select(x =>
                                        new
                                        {
                                            x.IsAfterDelivery,
                                            x.IsOverUsance,
                                            x.IsDoubtful,
                                            x.IsPostPoned,
                                            x.Amount,
                                            x.Interest,
                                            x.Penalty,
                                            x.IsPayed,
                                            x.PaymentStatus,
                                            x.DeliveryDate,
                                            x.InstallmentPenalty,
                                            x.InstallmentNumber,
                                            x.LifeInsurance,
                                            InstallmentPayments = x.InstallmentPaymentVOs.InstallmentPaymentVO
                                        })
                }
            }.ToJson();
        }

        private string SetSuccessfulResult(string message, int rsCode, string transactionCode)
        {
            List<InstallmentVO> installmentDetails = null;
            string defaultString = null;
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = new
                {
                    TransactionCode = transactionCode,
                    Title = defaultString,
                    Number = defaultString,
                    InstallmentCount = 0,
                    CurrencyName = defaultString,
                    DebtAmount = 0,
                    RemainingMainAmount = 0,
                    CustomerName = defaultString,
                    CustomerNumber = defaultString,
                    FileState = defaultString,
                    FileStatus = defaultString,
                    CurrencySwiftCode = defaultString,
                    InstallmentDetails = installmentDetails
                }
            }.ToSafeJson();
        }

        private string SetUnsuccessfulResult(Message message)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }
    }
}