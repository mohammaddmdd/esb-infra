using Mediator.In.External.Pichak.AcceptChequeWrapper.Models;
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

namespace Mediator.In.External.Pichak.AcceptChequeWrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerDetail = dispatcherMessage.GetExtraValue<List<string>>("CustomerDetailsList");
                var cheque = dispatcherMessage.GetExtraValue<string>("ChequeData");

                if (!customerDetail.Any())
                    throw new MediatorException("InvalidCustomer", 0);

                if (string.IsNullOrEmpty(cheque))
                    throw new MediatorException("InvalidChequeData", 0);

                var chequeItem = cheque.JsonDeserialize<ChequeModel>();
                var customerItems = customerDetail.Select(x => x.JsonDeserialize<CustomerModel>()).ToList();
                if (customerItems.Any(c => c.IsSuccess == false))
                {
                    dispatcherMessage.EndPointResponse = customerItems.Where(c => c.IsSuccess == false)
                        .Select(p => new { p.IsSuccess, p.RsCode, p.Message })
                        .First().ToJson();
                    return;
                }

                var pichakRequestModel = new Dictionary<string, object>
                {
                 { "sayadId",chequeItem.SayadId },
                 { "accept",chequeItem.Accept },
                 { "acceptor",new Acceptor
                    {
                        shahabId = customerItems.First().ResultData.Shahab,
                        idCode = GetCustomerIdCode(customerItems.First()),
                        idType = MapCustomerTypeToInt(customerItems.First().ResultData.CustomerType)}},
                 { "acceptDate",DateTime.Now.Date.GetShamsiDateString() + DateTime.Now.ToString("hhmmss")},
                };
                if (!string.IsNullOrEmpty(chequeItem.AcceptDescription))
                    pichakRequestModel.Add("acceptDescription", chequeItem.AcceptDescription);

                var acceptor = customerItems.First();
                var acceptorCustomerType = acceptor.ResultData.CustomerType.ToLower();
                if ((acceptorCustomerType == "realcustomer" || acceptorCustomerType == "foreignrealcustomer") && customerItems.Count > 1)
                {
                    var acceptorAgent = customerItems.Last();
                    var acceptorAgentCustomerType = acceptorAgent.ResultData.CustomerType;
                    pichakRequestModel.Add("acceptorAgent", new Acceptor
                    {
                        shahabId = customerItems.Last().ResultData.Shahab,
                        idCode = GetCustomerIdCode(acceptorAgent),
                        idType = acceptorAgentCustomerType == "RealCustomer" ? 1 :
                                 acceptorAgentCustomerType == "ForeignRealCustomer" ? 3 :
                                 throw new MediatorException("InvalidAcceptorAgent", 2121)
                    });
                }

                if (acceptorCustomerType == "legalcustomer" || acceptorCustomerType == "foreignlegalcustomer")
                {
                    if (customerItems.Count > 1)
                    {
                        var acceptorAgent = customerItems.Last();
                        var acceptorAgentCustomerType = acceptorAgent.ResultData.CustomerType;

                        pichakRequestModel.Add("acceptorAgent", new Acceptor
                        {
                            shahabId = customerItems.Last().ResultData.Shahab,
                            idCode = GetCustomerIdCode(acceptorAgent),
                            idType = acceptorAgentCustomerType == "RealCustomer" ? 1 :
                                     acceptorAgentCustomerType == "ForeignRealCustomer" ? 3 :
                                     throw new MediatorException("invalidAcceptoragent", 2121)
                        });
                    }
                    else
                        throw new MediatorException("AcceptorAgentIsMandatoryWhenAcceptorIsLegalCustomer", 2120);
                }

                var pichakReqJson = pichakRequestModel.ToJson();

                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.PICHAK.ACCEPTCHEQUE", pichakReqJson);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        #region Private Methods
        private int MapCustomerTypeToInt(string customerType)
        {
            switch (customerType)
            {
                case "RealCustomer":
                    return 1;
                case "LegalCustomer":
                    return 2;
                case "ForeignRealCustomer":
                    return 3;
                case "ForeignLegalCustomer":
                    return 4;
                default:
                    return 0;
            }
        }

        private string GetCustomerIdCode(CustomerModel customer)
        {
            switch (customer.ResultData.CustomerType)
            {
                case "RealCustomer":
                    return customer.ResultData.NationalCode;
                case "LegalCustomer":
                    return customer.ResultData.NationalCode;
                case "ForeignRealCustomer":
                    return customer.ResultData.UniversalId ?? customer.ResultData.NationalCode;  // or universalId
                case "ForeignLegalCustomer":
                    return customer.ResultData.UniversalId ?? customer.ResultData.NationalCode; // or universalId
                default:
                    return string.Empty;
            }
        }
        #endregion
    }
}
