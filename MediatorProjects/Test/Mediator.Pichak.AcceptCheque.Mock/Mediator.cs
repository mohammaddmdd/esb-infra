using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pichak.AcceptCheque.Mock
{
    class Mediator : ISingleFlowMediator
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

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var password = mediatorOptions["PichakPassword"];
                var userName = mediatorOptions["PichakUserName"];


                var auth = $"{userName}:{password}";
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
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

                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = SuccessEndpointResponse(chequeItem, message, "1010012345");
                dispatcherMessage.IsPreMediationStep = true;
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

        private string SuccessEndpointResponse(ChequeModel cheque, Message message, string traceId)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                cheque.SayadId,
                cheque.BankCode,
                RequestTraceId = traceId
            }.ToJson();
        }
    }
}
