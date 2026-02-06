using Mediator.In.External.Pichak.CancelChequeWrapper.Models;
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

namespace Mediator.In.External.Pichak.CancelChequeWrapper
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

               
                var customerItems = customerDetail.Select(x => x.JsonDeserialize<CustomerModel>()).ToList();
                if (customerItems.Any(x => x.IsSuccess == false))
                {
                    dispatcherMessage.EndPointResponse = customerItems.Where(x => x.IsSuccess == false)
                             .Select(p => new
                             {
                                 p.IsSuccess,
                                 p.RsCode,
                                 p.Message
                             }).First().ToJson();
                    return;
                }

                var chequeItem = cheque.JsonDeserialize<ChequeModel>();
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.PICHAK.CANCELCHEQUE", GeneratePichakRequestModel(chequeItem, customerItems).ToJson());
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
            private Dictionary<string, object> GeneratePichakRequestModel(ChequeModel chequeItem, List<CustomerModel> customerItems)
            {
                var pichakRequestModel = new Dictionary<string, object>
                {
                    {"sayadId", chequeItem.SayadId } ,
                    {"canceller", new Canceller
                    {
                        shahabId = customerItems.First().ResultData.Shahab,
                        idCode = GetCustomerIdCode(customerItems.First()),
                        idType = MapCustomerTypeToInt(customerItems.First().ResultData.CustomerType)
                    }} ,
                    {"cancelDate", DateTime.Now.Date.GetShamsiDateString() + DateTime.Now.ToString("hhmmss") } ,
                };

                if (!string.IsNullOrEmpty(chequeItem.CancelDescription))
                    pichakRequestModel.Add("cancelDescription", chequeItem.CancelDescription);

                var canceller = customerItems.First();
                var cancellerCustomerType = canceller.ResultData.CustomerType.ToLower();
                if ((cancellerCustomerType == "realcustomer" || cancellerCustomerType == "foreignrealcustomer") && customerItems.Count > 1)
                {
                    var cancellerAgent = customerItems.Last();
                    var cancellerAgentCustomerType = cancellerAgent.ResultData.CustomerType;
                    pichakRequestModel.Add("cancellerAgent", new Canceller
                    {
                        shahabId = customerItems.Last().ResultData.Shahab,
                        idCode = GetCustomerIdCode(cancellerAgent),
                        idType = cancellerAgentCustomerType == "RealCustomer" ? 1 :
                                 cancellerAgentCustomerType == "ForeignRealCustomer" ? 3 :
                                 throw new MediatorException("InvalidAcceptorAgent", 2121)
                    });
                }


                if (cancellerCustomerType == "legalcustomer" || cancellerCustomerType == "foreignlegalcustomer")
                {
                    if (customerItems.Count > 1)
                    {
                        var cancellerAgent = customerItems.Last();
                        var cancellerAgentCustomerType = cancellerAgent.ResultData.CustomerType;

                        pichakRequestModel.Add("cancellerAgent", new Canceller
                        {
                            shahabId = customerItems.Last().ResultData.Shahab,
                            idCode = GetCustomerIdCode(cancellerAgent),
                            idType = cancellerAgentCustomerType == "RealCustomer" ? 1 :
                                     cancellerAgentCustomerType == "ForeignRealCustomer" ? 3 :
                                     throw new MediatorException("invalidAcceptoragent", 2121)
                        });
                    }
                    else
                        throw new MediatorException("CancellerAgentIsMandatoryWhenCancellerIsLegalCustomer", 2120);
                }

                return pichakRequestModel;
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

        #endregion
    }
}
