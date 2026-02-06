using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text.RegularExpressions;

namespace Mediator.Cms.IssueBonCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                await Validation(requestManager, dispatcherMessage, model);

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CMSHttpUsername"];
                var password = mediatorOptions["CMSHttpPassword"];

                var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
                var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
                var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
                var publicKey = matchedItem.Groups[1].ToString();

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                       { "serviceName","issueBonCard"},
                       { "userName", username},
                       { "password",password},
                       {"customerName", model.CustomerName},
                       { "personnelCode", model.PersonnelCode },
                       { "nationalId", model.NationalId},
                       { "mobileNumber", model.MobileNumber},
                       { "amount", model.Amount.ToString()},
                       { "customerTypeStr", model.CustomerType },
                       { "textOnCard", model.TextOnCard},
                       { "customerNumber", model.CustomerNumber},
                       { "branchCode", model.BranchCode },
                       { "fileDesc", model.FileDesc },
                       { "organizationCode", model.OrganizationCode.ToString() },
                       { "cardGroupCode", model.CardGroupCode.ToString() },
                       { "firstChargeAccount", model.FirstChargeAccount },
                       { "payType", model.PayType},
                       { "depositNumber", model.DepositNumber},
                       { "setNewExpireDate", model.SetNewExpireDate.ToString()},
                       { "newExpireDate", model.NewExpireDate},
                       { "feePayType", model.FeePayType.ToString() },
                       { "payFeeAccountNumber", model.PayFeeAccountNumber},
                       { "transactionId", model.TransactionId},
                       { "publicKeyStr", publicKey},
                       { "deviceIP", model.DeviceIP },
                       { "terminalId", model.TerminalId },
                       { "terminalTypeCode", model.TerminalTypeCode }
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Inflow exc", ex);
                throw new MediatorException("Inflow exc", 0);
            }
        }

        private async Task Validation(IRequestManager requestManager, DispatcherMessage dispatcherMessage, RequestModel model)
        {
            var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(model.TransactionId, dispatcherMessage.Client);

            if (!isSuccess)
                throw new MediatorException("invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = rsCode, ParamName = "TransactionId" } });

            if (model.Amount != 0)
                if (string.IsNullOrEmpty(model.PayType))
                    throw new MediatorException("invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2914, ParamName = "PayType" } });
                else if (!model.PayType.All(char.IsDigit))
                    throw new MediatorException("invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "PayType" } });

            if (model.PayType == "2" && string.IsNullOrEmpty(model.DepositNumber))
                throw new MediatorException("invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2914, ParamName = "DepositNumber" } });

            if (model.FeePayType == 2 && string.IsNullOrEmpty(model.PayFeeAccountNumber))
                throw new MediatorException("invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2914, ParamName = "PayFeeAccountNumber" } });

            if (model.SetNewExpireDate.HasValue && model.SetNewExpireDate == true && string.IsNullOrEmpty(model.NewExpireDate))
                throw new MediatorException("invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2914, ParamName = "NewExpireDate" } });
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;

                await Policy<dynamic>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                 .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<IssueBonCardResponseVO>());

                if (serializedResult is IssueBonCardResponseVO responseModel)
                {
                    var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            message.RsCode,
                            Message = message.FaMessage,
                            ResultData = new
                            {
                                responseModel.PAN,
                                responseModel.PAN_PART1,
                                responseModel.PAN_PART2,
                                responseModel.PAN_PART3,
                                responseModel.PAN_PART4,
                                responseModel.CVV2,
                                responseModel.TRACK1,
                                responseModel.TRACK2,
                                responseModel.TRACK3,
                                responseModel.PersianName,
                                responseModel.EnglishName,
                                responseModel.IssueDate,
                                responseModel.ExpireDate,
                                responseModel.CifNo,
                                responseModel.NationalId,
                                responseModel.BonCardText,
                                responseModel.CRN,
                                responseModel.CRMNO,
                                responseModel.BranchCode,
                                responseModel.BranchName,
                                responseModel.AccountType,
                                responseModel.Address,
                                responseModel.CardGroupName,
                                responseModel.EnforcingBranchCode,
                                responseModel.MainAccountNumber,
                                responseModel.OrganizationName,
                                DocNumbers = responseModel.DocNumbers?.String
                            }
                        }.ToJson();
                    }
                    else
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, responseModel.Message);
                }
                else
                {
                    var failedResponseModel = serializedResult as FailedResponseModel;
                    var message = await requestManager.GetMessageWithCmsResponse(failedResponseModel.RsCode, failedResponseModel.InputData);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, failedResponseModel.Message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Outflow exc", ex);
                throw new MediatorException("Outflow exc", 0);
            }
        }

        private string SetUnsuccessResponse(int rscode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rscode,
                Message = responseMessage
            }.ToJson();
        }
    }
}
