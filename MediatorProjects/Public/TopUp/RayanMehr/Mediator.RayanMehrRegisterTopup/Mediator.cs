using Microsoft.Extensions.Logging;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.RayanMehrRegisterTopup
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                RequestModel requestItem;
                var extraValueModel = dispatcherMessage.GetExtraValue<string>("RegisterTopUp");
                if (!string.IsNullOrEmpty(extraValueModel))
                    requestItem = extraValueModel.JsonDeserialize<RequestModel>();
                else
                    requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (requestItem.MobileNumber.Length > 12 || requestItem.UserTid.Length > 20)
                    throw new MediatorException("ValidationExc", 1038);

                var (IsSuccess, TrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, requestItem.ReferenceId.ToString());
                if (!IsSuccess)
                    throw new MediatorException("CheckInputTrx", 0);

                var getTranasction = await dispatcherMessage.GetTransactionIdVer02(TrxId);

                if (!getTranasction.IsSuccess)
                    throw new MediatorException("CheckInputTrx", getTranasction.RsCode);

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var esbMerchantId = mediatorOptions["RayanMehrTopupMerchantId"];
                var username = mediatorOptions["RayanMehrTopupUsername"];
                var password = mediatorOptions["RayanMehrTopupPassword"];

                dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                { "SOAPAction", new[] { "http://tempuri.org/IEchargeServiceV7/RegisterTopup" } }
            };

                string request = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ray=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"">
                                    <soapenv:Header>
                                    <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                    <wsse:UsernameToken><wsse:Username>{username}</wsse:Username><wsse:Password>{password}</wsse:Password></wsse:UsernameToken></wsse:Security></soapenv:Header>
                                    <soapenv:Body>
                                          <tem:RegisterTopup>
                                             <!--Optional:-->
                                             <tem:request>
                                                <ray:Amount>{requestItem.Amount}</ray:Amount>
                                                <ray:MerchantId>{Int32.Parse(esbMerchantId)}</ray:MerchantId>
                                                <ray:MobileNumber>{requestItem.MobileNumber}</ray:MobileNumber>
                                                <ray:NationalCode>{requestItem.NationalCode}</ray:NationalCode>
                                                <!--Optional:-->
                                                <ray:OptionalMerchantData>{requestItem.UserTid}</ray:OptionalMerchantData>
                                                <ray:ProductId>{requestItem.ProductId}</ray:ProductId>
                                                <ray:ReferenceId>{requestItem.ReferenceId}</ray:ReferenceId>
                                             </tem:request>
                                          </tem:RegisterTopup>
                                       </soapenv:Body>
                                    </soapenv:Envelope>";
                dispatcherMessage.SecondaryBodyBytes = request.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                var transaction = new IrancellTopUpTransaction
                {
                    TransactionId = getTranasction.TransactionId,
                    UserTid = requestItem.UserTid,
                    ReferenceId = requestItem.ReferenceId.ToString(),
                    Amount = requestItem.Amount.ToString(),
                    MobileNumber = requestItem.MobileNumber,
                    ChargeType = requestItem.ProductId.ToString()
                };
                dispatcherMessage.Transactions.Add(new Transaction<IrancellTopUpTransaction>(getTranasction.TransactionId, dispatcherMessage.ClientId, transaction, TransactionKind.IrancellTopup));

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                Message message;
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IrancellTopUpTransaction)transaction.TransactionObject;

                if (response.Body.RegisterTopupResponse.RegisterTopupResult.StatusCode == "1" && response.Body.RegisterTopupResponse.RegisterTopupResult.ResultCode == "0")
                {
                    message = await requestManager.GetResultMessageByRsCode(1);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            EChargeId = response.Body.RegisterTopupResponse.RegisterTopupResult.TransactionId,
                            OperatorTId = response.Body.RegisterTopupResponse.RegisterTopupResult.OperatorTransactionId
                        }
                    }.ToJson();
                    transactionObject.IsSuccess = true;
                    transactionObject.RefillTransactionId = response.Body.RegisterTopupResponse.RegisterTopupResult.OperatorTransactionId;
                    transactionObject.EchargeId = response.Body.RegisterTopupResponse.RegisterTopupResult.TransactionId;
                }
                else
                {
                    if (response.Body.RegisterTopupResponse.RegisterTopupResult.ResultCode != "0")
                        message = await requestManager.GetThirdPartyResultMessages("RayanMehr", response.Body.RegisterTopupResponse.RegisterTopupResult.ResultCode);
                    else
                        message = await requestManager.GetResultMessageByRsCode(0);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                    transactionObject.IsSuccess = false;
                }

                transactionObject.Message = message.FaMessage;
                transaction.RsCode = message.RsCode;
                transactionObject.TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss");
                transactionObject.ErrorCode = response.Body.RegisterTopupResponse.RegisterTopupResult.ResultCode;

                dispatcherMessage.SetExtraValue("RayanMehrRegisterResponse", dispatcherMessage.EndPointResponse);

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowExc", ex);
                throw new MediatorException("OutflowExc", 0);
            }

        }
    }
}
