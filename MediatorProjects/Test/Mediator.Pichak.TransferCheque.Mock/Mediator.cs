using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Pichak.TransferCheque.Mock
    {
    class Mediator : ISingleFlowMediator
        {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
            {
            try
                {
                var customerDetail = dispatcherMessage.GetExtraValue<string>("CustomerDetails")
                    .JsonDeserialize<CustomerDetail>();
                if (customerDetail.IsSuccess)
                    {
                    var pichackModel = dispatcherMessage.BodyBytes.ConvertToString()
                        .JsonDeserialize<PichakRequestModel>();
                    var holder = CreateHolderDataBasedOnCustomerType(customerDetail.ResultData);
                    var date = DateTime.Now;
                    var pichakRequestModel = new Dictionary<string, object>
                    {
                        {"holder", holder},
                        {"signers", pichackModel.signers},
                        {"sayadId", pichackModel.sayadId},
                        {"acceptTransfer", pichackModel.acceptTransfer},
                        {"description", pichackModel.description},
                        {"transferDate", date.Date.GetShamsiDateString() + date.TimeOfDay.ToString("hhmmss")},

                    };
                    if (!string.IsNullOrEmpty(pichackModel.toIban))
                        pichakRequestModel.Add("toIban", "IR" + pichackModel.toIban);
                    if (!string.IsNullOrEmpty(pichackModel.reason))
                        pichakRequestModel.Add("reason", pichackModel.reason);
                    if (pichackModel.giveBack.HasValue)
                        pichakRequestModel.Add("giveBack", pichackModel.giveBack.ToSafeString());
                    if (pichackModel.receivers != null)
                    {
                        var recievers = new List<object>();
                        foreach (var receiver in pichackModel.receivers)
                        {
                            var receiverobject = new Dictionary<string, object>
                        {
                            {"name", receiver.name},
                            {"idCode", receiver.idCode},
                            {"idType", receiver.idType}

                        };
                            if (!string.IsNullOrEmpty(receiver.shahabId))
                                receiverobject.Add("shahabId", receiver.shahabId);
                            recievers.Add(receiverobject);
                        }
                        if (recievers.Any())
                            pichakRequestModel.Add("receivers", recievers);
                    }

                    dispatcherMessage.SecondaryBodyBytes = pichakRequestModel.ToJson().ConvertToBytes();


                    var auth =
                        $"{SystemSettings.RequestManagerOptions.MediatorOptions["PichakUserName"]}:{SystemSettings.RequestManagerOptions.MediatorOptions["PichakPassword"]}";
                    if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                        dispatcherMessage.RequestHeaders.Add("Authorization",
                            new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
                    else
                        dispatcherMessage.RequestHeaders["Authorization"] = new[]
                            {$"Basic {Convert.ToBase64String(auth.ConvertToBytes())}"};

                    var requestTraceId = "1010012548";
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new
                        {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        RequestTraceId = requestTraceId,
                        ResultCode = 1
                        }.ToJson();

                    dispatcherMessage.IsPreMediationStep = true;

                    }
                }
            catch (MediatorException)
                {
                throw;
                }
            catch (Exception ex)
                {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
                }
            }
        private Holder CreateHolderDataBasedOnCustomerType(ResultData resultData)
            {
            return new Holder
                {
                shahabId = resultData.Shahab,
                idType = (int)resultData.CustomerType,
                idCode = (resultData.CustomerType == CustomerType.RealCustomer || resultData.CustomerType == CustomerType.LegalCustomer) ? resultData.NationalCode :
                            (resultData.CustomerType == CustomerType.ForeignLegalCustomer || resultData.CustomerType == CustomerType.ForeignRealCustomer) ? !string.IsNullOrEmpty(resultData.UniversalId) ? resultData.UniversalId : resultData.NationalCode : ""
                };
            }

        }
    }
