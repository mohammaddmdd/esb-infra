using Mediator.In.External.Pichak.TransferChequeWrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.External.Pichak.TransferChequeWrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerDetail = dispatcherMessage.GetExtraValue<string>("CustomerDetails").JsonDeserialize<CustomerDetail>();
                if (customerDetail.IsSuccess)
                {
                    var pichackModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<PichakRequestModel>();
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
                        pichakRequestModel.Add("toIban", pichackModel.toIban);
                    if (!string.IsNullOrEmpty(pichackModel.reason))
                        pichakRequestModel.Add("reason", pichackModel.reason);
                    if (pichackModel.giveBack.HasValue)
                        pichakRequestModel.Add("giveBack", pichackModel.giveBack);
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
                    var pichakReqJson = pichakRequestModel.ToJson();

                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.PICHAK.TRANSFERCHEQUE", pichakReqJson);
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.ContentType = "application/json";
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
        #region Private Methods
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
        #endregion
    }
}
